using Microsoft.AspNetCore.Components;

namespace BPASPTemplateNC8V2.Components.Layout
{
    public partial class NavMenu
    {
        [Inject]
        NavigationManager _navigationManager { get; set; }
        public void btnMenu()
        {
            _navigationManager.NavigateTo("AppControl");
        }
    }
}
