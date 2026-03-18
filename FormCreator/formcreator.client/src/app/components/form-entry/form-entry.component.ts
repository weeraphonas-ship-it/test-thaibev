import { Component, OnInit } from '@angular/core';
import { FormViewModel } from '../../models/form.model';
import { Router } from '@angular/router';
import { FormService } from '../../services/form.service';

@Component({
  selector: 'form-entry',
  templateUrl: './form-entry.component.html',
  styleUrls: ['./form-entry.component.css'],
  standalone: false,
})
export class FormEntryComponent implements OnInit {


  public maxLenghtFormName: number = 50; // config
  public maxLengthChoiceText: number = 100; // config

  public form: FormViewModel = new FormViewModel();
  constructor(private router: Router, private formService: FormService) { }

  ngOnInit() {
    this.initChoice();
  }

  private initChoice(): void {
    this.form.choices = [];
    for (let i = 1; i <= 4; i++) {
      this.form.choices.push({
        seq: i,
        choiceText: ''
      });
    }
  }

  public onClickCreateForm(): void {

    this.formService.createForm(this.form).subscribe(
      () => this.router.navigate(['form-list'])
    );
  }

  public onClickCancelForm(): void {
    this.router.navigate(['form-list']);
  }


}
