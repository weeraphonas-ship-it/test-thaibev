import { Component, OnInit } from '@angular/core';
import { FormChoiceViewModel, FormViewModel } from '../../models/form.model';
import { FormService } from '../../services/form.service';
import { Router } from '@angular/router';
import { Observable, of, startWith, Subject, switchMap } from 'rxjs';

@Component({
  selector: 'form-list',
  templateUrl: './form-list.component.html',
  styleUrls: ['./form-list.component.css'],
  standalone: false,
})
export class FormListComponent implements OnInit {

  private reload$ = new Subject<void>();

  public forms$ = this.reload$.pipe(
    startWith(null),
    switchMap(() => this.formService.queryFormList())
  );

  constructor(private formService: FormService, private router: Router) {
  }

  ngOnInit() {
    this.loadFormList();
  }

  private loadFormList(): void {
    this.reload$.next();
  }

  public onClickAddQuestion(): void {
    this.router.navigate(['/form-entry']);
  }

  public onChoiceSelected(form: FormViewModel, choice: FormChoiceViewModel): void {
    form.seletedChoiceSeq = choice.seq;
  }

  public onClickDeleteForm(form: FormViewModel): void {
    if (confirm(`คุณต้องการลบแบบสอบถาม "${form.formName}" ใช่หรือไม่?`)) {
      this.formService.deleteForm({ id: form.id, modifiedTime: form.modifiedTime }).subscribe(() => {
        this.loadFormList();
      });

    }
  }
}
