using Domain.Interfaces;
using Domain.Models;
using Domain.ViewModels;
using Domain.ViewModels.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Service.Implements
{
    public class FormService : IFormService
    {
        private readonly AppDbContext _context;
        public FormService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<QueryFormListResult>> QueryFormList()
        {
            var form = _context.Forms.ToList();
            var choice = _context.FormChoices.ToList();
            List<QueryFormListResult> res = (await _context.Forms.Include(x => x.Choices).AsNoTracking().ToListAsync()).Select(x => new QueryFormListResult()
            {
                Id = x.Id,
                Seq = x.Seq,
                FormName = x.FormName,
                ModifiedTime = x.ModifiedTime,
                SeletedChoiceSeq = x.SelectedChoiceSeq,
                Choices = x.Choices.Select(c => new FormChoiceViewModel()
                {
                    Seq = c.Seq,
                    ChoiceText = c.ChoiceText
                }).OrderBy(o => o.Seq).ToList()
            }).OrderBy(o => o.Seq).ToList();

            return res;
        }

        public async Task CreateForm(CreateFormParam param)
        {
            var now = DateTime.UtcNow;

            var err = new AppException();
            ValidateCreateForm(param, err);
            err.ThrowIfError();

            //using var transaction = _context.Database.BeginTransaction();

            try
            {
                var maxSeq = await _context.Forms.MaxAsync(x => x.Seq);
                var form = new Form
                {
                    Seq = maxSeq + 1,
                    FormName = param.FormName,
                    SelectedChoiceSeq = param.SeletedChoiceSeq,
                    CreatedTime = now,
                    ModifiedTime = now,
                };
                _context.Forms.Add(form);
                _context.SaveChanges();

                foreach (var item in param.Choices)
                {
                    var choice = new FormChoice
                    {
                        ChoiceText = item.ChoiceText,
                        FormId = form.Id,
                        Seq = item.Seq,
                    };
                    _context.FormChoices.Add(choice);
                }
                _context.SaveChanges();


                //await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                //Log Exception
                //await transaction.RollbackAsync();

                err.AddError("Error When Create Form.");
                err.ThrowIfError();
            }
        }
        private void ValidateCreateForm(CreateFormParam param, AppException err)
        {
            var choiceAmountConfig = 4; // should keep in config to easy change in future
            if (string.IsNullOrWhiteSpace(param.FormName))
            {
                err.AddError("Please enter formName.");
            }

            err.ThrowIfError();

            if (_context.Forms.Any(x => x.FormName == param.FormName))
            {
                err.AddError("This formName is Duplicated.");
            }

            if (param.Choices.Count() != choiceAmountConfig)
            {
                err.AddError($"Form much have {choiceAmountConfig} choices.");
            }

            err.ThrowIfError();

            foreach (var choice in param.Choices)
            {
                if (string.IsNullOrWhiteSpace(choice.ChoiceText))
                {
                    err.AddError($"Please enter choice {choice.Seq}.");
                }

                if(param.Choices.Any(x => !string.IsNullOrWhiteSpace(x.ChoiceText) && x.ChoiceText == choice.ChoiceText && x.Seq != choice.Seq))
                {
                    err.AddError("Some answer is duplicated.");
                }
            }
        }
        public async Task DeleteForm(DeleteFormParam param)
        {
            var err = new AppException();
            var form = await _context.Forms.FirstOrDefaultAsync(x => x.Id == param.Id);

            if (form == null)
            {
                err.AddError("This form does not exists.");
                err.ThrowIfError();
            }

            if (form?.ModifiedTime != param.ModifiedTime)
            {
                err.AddError("This form doesis already edited. Please refresh your screen and try again.");
                err.ThrowIfError();
            }

            var choices = await _context.FormChoices.Where(x => x.FormId == param.Id).ToListAsync();

            //using var transaction = _context.Database.BeginTransaction();

            try
            {
                _context.FormChoices.RemoveRange(choices);
                _context.Forms.Remove(form);

                await _context.SaveChangesAsync();
                //await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                //Log Exception
                //await transaction.RollbackAsync();

                err.AddError("Error When Create Form.");
                err.ThrowIfError();
            }
        }
    }
}
