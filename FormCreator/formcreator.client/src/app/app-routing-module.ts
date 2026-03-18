import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { FormEntryComponent } from './components/form-entry/form-entry.component';
import { FormListComponent } from './components/form-list/form-list.component';

const routes: Routes = [
  {
    path: 'form-list',
    component: FormListComponent
  },
  {
    path: 'form-entry',
    component: FormEntryComponent
  }
  ,{
    path: '**',
    redirectTo: 'form-list'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
