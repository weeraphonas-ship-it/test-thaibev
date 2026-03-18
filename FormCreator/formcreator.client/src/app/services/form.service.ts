import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';
import {
  QueryFormListResult,
  CreateFormParam,
  DeleteFormParam
} from '../models/form.model';

@Injectable({
  providedIn: 'root'
})
export class FormService {
  private baseUrl = 'https://localhost:7098/Form';

  constructor(private http: HttpClient) { }

  queryFormList(): Observable<QueryFormListResult[]> {
    return this.http.get<QueryFormListResult[]>(`${this.baseUrl}/QueryFormList`).pipe(
      catchError(err => this.handleError(err))
    );;
  }

  createForm(param: CreateFormParam): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/CreateForm`, param).pipe(
      catchError(err => this.handleError(err))
    );;
  }

  deleteForm(param: DeleteFormParam): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/DeleteForm`, param).pipe(
      catchError(err => this.handleError(err))
    );
  }

  private handleError(error: any) {
    debugger;
    const message = error?.error?.message || error?.message || 'Server error';

    alert(message);

    return throwError(() => new Error(message));
  }
}