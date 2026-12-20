// ASP.NET Core istek hattını ağ veya tarayıcı açmadan çalıştırır.
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.WebUtilities;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

internal class Browser(RequestDelegate pipeline, IServiceProvider root)
{
    readonly Dictionary<string,string> jar = new();
    string token = "";
    public string Location = "";
    public async Task<string> Send(string target, int expected = 200, Dictionary<string,string>? data = null, bool csrf=true)
    {
        await using var scope = root.CreateAsyncScope();
        var http = new DefaultHttpContext();
        http.RequestServices = scope.ServiceProvider;
        root.GetRequiredService<IHttpContextAccessor>().HttpContext = http;
        http.Connection.RemoteIpAddress = IPAddress.Loopback;
        var req=http.Request;
        var res=http.Response;
        var url=new Uri("http://localhost" + target);
        req.Method=data==null?"GET":"POST";
        req.Host=new HostString("localhost");
        req.Path=url.AbsolutePath;
        req.QueryString=new QueryString(url.Query);
        req.Scheme="http";
        req.Protocol="HTTP/1.1";
        req.Headers.Cookie=string.Join("; ",jar.Select(e=>e.Key+"="+e.Value));
        if(data!=null)
        {
            if(csrf && token.Length>0) data["__RequestVerificationToken"]=token;
            var bytes=await new FormUrlEncodedContent(data).ReadAsByteArrayAsync();
            req.ContentType="application/x-www-form-urlencoded";
            req.ContentLength=bytes.Length;
            req.Body=new MemoryStream(bytes);
            http.Features.Set<IHttpRequestBodyDetectionFeature>(new BodyFlag());
        }
        using var output = new MemoryStream();
        res.Body=output;
        await pipeline(http);
        await res.CompleteAsync();
        foreach(var cookie in res.Headers.SetCookie)
        {
            var kv=cookie!.Split(';')[0].Split('=',2);
            if(kv[1]=="")jar.Remove(kv[0]); else jar[kv[0]]=kv[1];
        }
        var body = Encoding.UTF8.GetString(output.ToArray());
        var match=Regex.Match(body,"name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        if(match.Success)token=match.Groups[1].Value;
        Location=res.Headers.Location.ToString();
        Console.WriteLine($"{req.Method} {target} -> {res.StatusCode} {Location}");
        if(res.StatusCode!=expected)throw new Exception("Yanlış HTTP sonucu: "+body[..Math.Min(300,body.Length)]);
        return WebUtility.HtmlDecode(body);
    }
    class BodyFlag : IHttpRequestBodyDetectionFeature { public bool CanHaveBody => true; }
}
public static class Smoke
{
    public static async Task Run(WebApplication app)
    {
        #pragma warning disable ASP0014
        app.UseEndpoints(_ => { });
        #pragma warning restore ASP0014
        var pipeline=((IApplicationBuilder)app).Build();
        var admin=new Browser(pipeline,app.Services);
        var member=new Browser(pipeline,app.Services);
        var guest=new Browser(pipeline,app.Services);
        static void Check(bool ok, string name)
        {
            if(!ok)throw new Exception("Başarısız: "+name);
            Console.WriteLine("OK "+name);
        }
        var secret="Test!7xA"+Guid.NewGuid().ToString("N");
        await guest.Send("/");
        await guest.Send("/Admin",302);
        await guest.Send("/Question/Ask",302);
        await guest.Send("/Account/Login",302);
        await admin.Send("/Account/Setup");
        await admin.Send("/Account/Setup",302,new(){{"Password",secret},{"ConfirmPassword",secret}});
        await guest.Send("/Account/Setup",404);
        await admin.Send("/Admin");
        var negotiation=await admin.Send("/hubs/admin/negotiate?negotiateVersion=1",200,new());
        Check(negotiation.Contains("connectionToken"),"SignalR negotiate");
        await guest.Send("/hubs/admin/negotiate?negotiateVersion=1",401,new());
        await member.Send("/Account/Register");
        var user=new Dictionary<string,string>{{"Username","testuye"},{"FullName","Deniz Aydın"},{"Email","deniz@example.test"},{"Password",secret},{"ConfirmPassword",secret},{"Role","Admin"}};
        await member.Send("/Account/Register",302,user);
        await member.Send("/Admin",302);
        Check(member.Location.Contains("AccessDenied"),"Üye admin olamaz");
        await member.Send("/hubs/admin/negotiate?negotiateVersion=1",302,new());
        await member.Send("/Question/Ask");
        var question=new Dictionary<string,string>{{"Title","ASP.NET Core ile canlı bildirim nasıl gönderilir?"},{"Content","Soru eklendiğinde sayfayı yenilemeden yöneticiyi haberdar etmek istiyorum. SignalR bağlantısını nerede başlatmalıyım?"},{"CategoryId","1"},{"Tags","2"}};
        await member.Send("/Question/Ask",400,new(question),csrf:false);
        await member.Send("/Question/Ask",302,question);
        var id=member.Location.Split('/').Last();
        var detail="/Question/Detail/"+id;
        Check((await member.Send(detail)).Contains("onay bekliyor"),"Onay bekleyen soru");
        await guest.Send(detail,404);
        await admin.Send("/AdminQuestion?isApproved=false");
        Check((await admin.Send("/AdminQuestion/ToggleApprove",200,new(){{"id",id}})).Contains("\"success\":true"),"Soru onayı");
        await guest.Send(detail);
        await admin.Send(detail);
        await admin.Send("/Question/Reply",302,new(){{"id",id},{"content","Yönetim panelinde SignalR bağlantısını aç. Soru kaydedilince sunucudan PortalChanged olayını yayınla. Tarayıcı bu olayı aldığında sayaçları güncelleyebilir."}});
        var html=await member.Send(detail);
        string answer=Regex.Match(html,"id=\"answer-([0-9]+)\"").Groups[1].Value;
        Check(answer!="","Yanıt görünür");
        await admin.Send("/Question/Accept",302,new(){{"answerId",answer}});
        Check(admin.Location.Contains("AccessDenied"),"Sahiplik denetimi");
        await member.Send("/Question/Accept",302,new(){{"answerId",answer}});
        await member.Send("/Question/Vote",400,new(){{"id",id},{"value","1"}});
        Check((await member.Send("/Question/Vote",200,new(){{"id",id},{"answerId",answer},{"value","1"}})).Contains("\"score\":1"),"Oy");
        Check((await member.Send(detail)).Contains("Kabul edilen çözüm"),"Çözüm görünür");
        await member.Send("/Question/Report",302,new(){{"id",id},{"answerId",answer},{"reason","Örnek kod eklenebilir mi?"}});
        await admin.Send("/AdminReport");
        await admin.Send("/AdminUser");
        await admin.Send("/AdminTag");
        await admin.Send("/AdminCategory");
        await admin.Send("/AdminAnswer");
        await admin.Send("/AdminQuestion/Edit/"+id);
        await admin.Send("/Admin");
        await member.Send("/Home/Member/5");
        await member.Send("/Home/Categories");
        await member.Send("/Home/Tags");
        await member.Send("/Account/Profile");
        await member.Send("/?sort=popular");
        await member.Send("/?sort=solved");
        await member.Send("/?sort=new&page=2");
        await admin.Send("/Admin/Stats");
        await member.Send("/?sort=open");
        Check((await member.Send("/?search=SignalR")).Contains("canlı bildirim"),"Arama");
        await member.Send("/?category=1&tag=2");
        await member.Send("/");
        await admin.Send("/AdminAnswer/ToggleActive",200,new(){{"id",answer}});
        Check(!(await guest.Send(detail)).Contains("Kabul edilen çözüm"),"Gizlenen çözüm kaldırıldı");
        Check((await admin.Send("/AdminUser/ChangeRole",200,new(){{"id","1"},{"role","User"}})).Contains("\"success\":false"),"Kendi rolünü düşüremez");
        await admin.Send("/AdminUser/ChangeRole",200,new(){{"id","5"},{"role","Admin"}});
        await member.Send("/Account/Profile",302);
        await member.Send("/Account/Login");
        await member.Send("/Account/Login",302,new(){{"EmailOrUsername","testuye"},{"Password",secret}});
        await member.Send("/Admin");
        await admin.Send("/AdminUser/ToggleActive",200,new(){{"id","5"}});
        await member.Send("/Admin",302);
        Console.WriteLine("OK Tüm kontroller geçti.");
    }
}
