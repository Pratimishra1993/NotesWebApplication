using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesWebApplication.Context;
using NotesWebApplication.Models;
using System;
using System.Diagnostics;

namespace NotesWebApplication.Controllers
{
    public class NotesController : Controller
    {
        private readonly NotesDbContext DbContext;
        public NotesController(NotesDbContext context)
        {
            DbContext = context;
        }
        public async Task<IActionResult> NotesIndex()
        {
            var notesDetails = await DbContext.Notes.OrderByDescending(n => n.CraetedDate).ToListAsync();

            return View(notesDetails);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotes(NotesModel notesContain)
        {
            DbContext.Notes.Add(notesContain);
            await DbContext.SaveChangesAsync();
            return RedirectToAction(nameof(NotesIndex));
        }

        //[HttpPatch]
        [HttpPost]
        public async Task<IActionResult> EditNotes(NotesCommon.GlobalEnums.NotePriority priority, int noteId, string notesContain)
        {
            NotesModel notesToEdit = await DbContext.Notes.FirstOrDefaultAsync(x => x.NoteId == noteId);
            if (notesToEdit != null)
            {

                notesToEdit.Priority = priority;
                notesToEdit.Notes = notesContain;
                notesToEdit.ModifiedDate = DateTime.Now;

                await DbContext.SaveChangesAsync();
                TempData["SuccessMessage"] = "Note updated successfully.";
                return RedirectToAction(nameof(NotesIndex));
            }
            else
            {
                //notes not found
                return RedirectToAction(nameof(NotesIndex));
            }

        }

        [HttpPost]
        public async Task<IActionResult> DeleteNotes( int noteId)
        {
            NotesModel notesToDelete = await DbContext.Notes.FirstOrDefaultAsync(x => x.NoteId == noteId);
            if (notesToDelete != null)
            {
                DbContext.Notes.Remove(notesToDelete);
                await DbContext.SaveChangesAsync();
                TempData["SuccessMessage"] = "Note deleted successfully.";
                return RedirectToAction(nameof(NotesIndex));
            }
            else
            {
                //notes not found
                return RedirectToAction(nameof(NotesIndex));
            }


        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
