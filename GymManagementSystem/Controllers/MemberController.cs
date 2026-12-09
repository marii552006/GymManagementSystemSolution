using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementSystem.Controllers
{
    public class MemberController: Controller
    {
    private readonly IMemberService _memberService;
    private readonly IAttachmentService _attachmentService;
        public MemberController(IMemberService memberService ,IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();  
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var member = await _memberService.CreateMemberAsync(model, ct);

            if (!member)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member. Please check the input data.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model, CancellationToken ct)
        {
        var result= await _memberService.UpdateMemberDetailsAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changing were saved.");
                return View(model);
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Member cannot deleted";
                return RedirectToAction(nameof(Index));
            }
            
            TempData["SuccessMessage"] = "Member deleted successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Picture(int memberId, CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(memberId, ct);
            if (string.IsNullOrEmpty(photo))
            {
                return NotFound();
            }
            var file = _attachmentService.GetFile(photo, "MemberPictures");
            if(file is null)
            {
                return NotFound();
            }
            return File(file.Value.Stream, file.Value.ContentType);
        }
    }
}
