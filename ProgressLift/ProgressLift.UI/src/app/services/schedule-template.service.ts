import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ScheduleTemplate } from '../models/schedule-template.model';
import { CreateScheduleTemplate } from '../models/create-schedule-template.model';

@Injectable({
  providedIn: 'root'
})

export class ScheduleTemplateService {
  private apiUrl = 'http://localhost:5042/ScheduleTemplate';

  constructor(private http: HttpClient) { }

  getTemplateByUserId(userId: number): Observable<ScheduleTemplate> {
    return this.http.get<ScheduleTemplate>(`${this.apiUrl}/user/${userId}`);
  }

  createTemplate(template: ScheduleTemplate): Observable<ScheduleTemplate> {
    return this.http.post<ScheduleTemplate>(this.apiUrl, template);
  }

  deleteTemplate(templateId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${templateId}`);
  }

  updateTemplate(template: ScheduleTemplate): Observable<ScheduleTemplate> {
    return this.http.put<ScheduleTemplate>(`${this.apiUrl}/${template.id}`, template);
  }

  getAllTemplatesByUserId(userId: number): Observable<CreateScheduleTemplate[]> {
    return this.http.get<CreateScheduleTemplate[]>(`${this.apiUrl}/all/user/${userId}`);
  }

  getTemplateById(templateId: number): Observable<ScheduleTemplate> {
    return this.http.get<ScheduleTemplate>(`${this.apiUrl}/${templateId}/template`);
  }
}
