using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management.Controllers
{
    [Authorize]
    public class MembersController :Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MembersController(
            IMemberService memberService,
            IAttachmentService attachmentService
            )
        {
            this._memberService = memberService;
            this._attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
          var result = await  _memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
           var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
            }
            return View(result);
        }
        [HttpGet]
        public IActionResult Create(CancellationToken ct = default)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMembreViewModel createMember,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);
           var result = await _memberService.createMemberAsync(createMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email Or Phone Alradu Exist");
                return View(createMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfuly";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
           var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,EditMemberViewModel editMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(editMember);
           var result = await _memberService.UpdateMemberAsync(id, editMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild To UpdateMember");
                return View(editMember);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction("Details",new {id=id});
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if(memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(memberViewModel);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct = default)
        {
           var result = await _memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Faild To Deleted";
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Picture(int id,CancellationToken ct = default)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
           var file =  _attachmentService.GetFile(photo, "MembersPhotos");
            if (file is null) return NotFound();
            return File(file.Value.Stream, file.Value.ContentType);
        }
    }
}
