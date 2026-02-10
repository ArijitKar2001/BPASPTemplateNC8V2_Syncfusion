using Microsoft.AspNetCore.Components;

namespace BPASPTemplateNC8V2.Components.Pages
{   
    public partial class MyDefaultPage
    {
        [Inject]
        public NavigationManager Navigation { get; set; }

        public void Login_Click()
        {
            Navigation.NavigateTo("loginPage");

        }
        public void LoginReset_Click()
        {
            Navigation.NavigateTo("loginResetPage");

        }
    }
}
