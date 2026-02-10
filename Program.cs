using BHSAPIBaseNC8.DBConnection;
using BPASPTemplateNC8V2.Components;
using Syncfusion.Blazor;
using Syncfusion.Licensing;

namespace BPASPTemplateNC8V2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddSyncfusionBlazor();
            SyncfusionLicenseProvider.RegisterLicense("MzQ4NjQ5N0AzMjM3MmUzMDJlMzBqWUtLY01DRGdVSmJ6aGVVWWFvNnF2L0NMaDhBMXQwSWgxOHpTZFZKZE5ZPQ==");

            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            //Activating connection manager
            new ConnectionManagerHelper();

            //Adding MyGlobal in service
            builder.Services.AddScoped<myGlobal>();

            var app = builder.Build();

            //The below part of the code is not a standard requirement of blazor template. This block we found from Microsoft to make Blazor application deploy in IIS server as sub application under default site.
            //Blazor template default publish can be deployed as site only. (In that case the below block not needed). 
            //With the below block, also need to update in App.razor base href and the navigation manager page call (need to remove '/')
            //Note by B.Sinha at 07-OCT-2024
            app.MapBlazorHub("/BPASPTemplateNC8V2");
            app.Map("/BPASPTemplateNC8V2/signalr", subapp =>
            {
                subapp.UsePathBase("/BPASPTemplateNC8V2/signalr");
                subapp.UseRouting();
                subapp.UseEndpoints(endpoints => endpoints.MapBlazorHub());
            });

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
