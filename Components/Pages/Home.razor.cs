using Microsoft.AspNetCore.Components;

namespace BPASPTemplateNC8V2.Components.Pages
{
    public partial class Home
    {
        [Inject]
        NavigationManager _navigationManager { get; set; }
        [Inject]
        myGlobal myGlobalInstance { get; set; }

        protected override void OnInitialized()
        {
            if (myGlobalInstance.CUR_LOGIN_STATE != "2")
            {
                _navigationManager.NavigateTo("loginPage");
            }
        }
    }
}
