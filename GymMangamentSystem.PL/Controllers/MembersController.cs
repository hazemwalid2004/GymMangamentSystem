using GymManagmentSystem.BLL.Services.Classes;
using GymManagmentSystem.BLL.Services.Interfaces;
using GymManagmentSystem.BLL.ViewModels.MemberViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymMangamentSystem.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberservice;


        public MembersController(IMemberService memberservice)

        {
            _memberservice = memberservice;
        }
        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberservice.GetAllMemberAsync(ct);
            return View(members);
        }
        #endregion
        #region Create
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {

            if (!ModelState.IsValid)
                return View(nameof(Create), model);

            var Result = await _memberservice.CreateMemberAsync(model, ct);

            if (Result)
            {
                TempData["SuccessMessage"] = "Member created successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create member.";
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region MemberDetails
        [HttpGet]
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var Member = await _memberservice.GetMemberDetailsAsync(id, ct);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found.";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);
        }
        #endregion
        #region HealthRecordDetails
        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var record = await _memberservice.GetMemberHealthRecordAsync(id, ct);
            if (record is null)
            {
                TempData["ErrorMessage"] = "HealthRecord Not Found.";
                return RedirectToAction(nameof(Index));
            }
            return View(record);
        }
        #endregion
        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var Member = await _memberservice.GetMembertoUpdateAsync(id, ct);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found.";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);

        }
        [HttpPost]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberservice.UpdateMemberDetailsAsync(id, model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Edited successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Failed to Edit member.";

            return View(result);
        }

        #endregion
        #region Delete 
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member  = await _memberservice.GetMemberDetailsAsync(id, ct);
            if (member is null )
            {
                TempData["ErrorMessage"] = "Member Not Found.";
                return RedirectToAction(nameof(Index));

            }

            return View();
            
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberservice.RemoveMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted successfully.";

            }
            TempData["ErrorMessage"] = "Failed to deldte member.";

            return RedirectToAction(nameof(Index));
        #endregion
        }
    }
}

