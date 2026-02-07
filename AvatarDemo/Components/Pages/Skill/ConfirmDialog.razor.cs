using AvatarDemo.Models.Dtos;
using AvatarDemo.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AvatarDemo.Components.Pages.Skill
{
    public class ConfirmDialogBase : ComponentBase
    {
        [Inject] IJSRuntime JS { get; set; }
        [Inject] ISkillService SkillService { get; set; }

        [Parameter]
        public SkillDto newSkill { get; set; }
        [Parameter]
        public EventCallback closedDialog { get; set; }

        protected async void HandleSubmit()
        {
            if (newSkill != null)
            {
                await SkillService.DeleteSkill(newSkill);

                await JS.InvokeVoidAsync("eval", @"
                    var modalEl = document.getElementById('DeleteSkillModal');
                    if(modalEl){
                        var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
                        modal.hide();
                    }
                ");

                await closedDialog.InvokeAsync();
            }
        }
    }
}
