using AvatarDemo.Models.Dtos;
using AvatarDemo.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AvatarDemo.Components.Pages.Skill
{
    public class IndexBase : ComponentBase
    {
        [Inject] ISkillService SkillService { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        protected List<SkillDto> skills { get; set; } = new();

        [SupplyParameterFromForm(FormName = "AddEditSkillForm")]
        protected SkillDto newSkill { get; set; } = new SkillDto();
        protected string errorMessage = "";
        protected string isAddEdit = "";
        protected override async Task OnInitializedAsync()
        {
            await LoadData();
            base.OnInitialized();
        }

        private async Task LoadData()
        {
            skills = await SkillService.GetAllSkills();
        }

        protected async Task HandleAddEdit()
        {
            if (newSkill != null)
            {
                var isValid = await SkillService.IsValidName(newSkill.Name, newSkill.Id);
                if (isValid)
                {
                    errorMessage = "Skill name already exists";
                    return;
                }
                if (newSkill.Id == 0 || newSkill.Id == null)
                    await SkillService.AddSkill(newSkill);
                else
                    await SkillService.UpdateSkill(newSkill);

                await LoadData();

                await JS.InvokeVoidAsync("eval", @"
                    var modalEl = document.getElementById('AddEditSkillModal');
                    if(modalEl){
                        var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
                        modal.hide();
                    }
                ");


                ResetForm();
            }
        }

        protected void ResetForm()
        {
            newSkill = new SkillDto();
        }

        protected void SetDescription(string value)
        {
            isAddEdit = value;
        }

        protected async void EditSkill(SkillDto skill)
        {
            SetDescription("Edit");
            newSkill = skill;
            await JS.InvokeVoidAsync("eval", "var m = new bootstrap.Modal(document.getElementById('AddEditSkillModal')); m.show();");
        }

        protected async void DeleteSkill(SkillDto skill)
        {
            newSkill = skill;
            await JS.InvokeVoidAsync("eval", "var m = new bootstrap.Modal(document.getElementById('DeleteSkillModal')); m.show();");
        }

        protected async void ClosedDialog()
        {
            skills = new List<SkillDto>();
            await LoadData();
            StateHasChanged();
        }
    }
}
