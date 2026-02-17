import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RegisterComponent } from './page-components/registration-form/registration-form.component';
import { AuthGuard } from './guards/auth.guard';
import { LoginComponent } from './page-components/login-form/login-form.component';
import { HomeComponent } from './page-components/home/home.component';
import { SchedulePageComponent } from './page-components/schedule-page/schedule-page.component';
import { ScheduleTemplateComponent } from './page-components/schedule-template-page/schedule-template.component';
import { PublicLayoutPage } from './public-layout/public-layout-page.component';
import { PrivateLayoutPage } from './private-layout/private-layout-page.component';
import { ExerciseTypePageComponent } from './page-components/exercise-type-page/exercise-type-page.component';
import { ExercisePageComponent } from './page-components/exercise-page/exercise-page.component';
import { TrainersListPageComponent } from './page-components/trainers-list-page/trainers-list-page.component';
import { TrainerProfilePageComponent } from './page-components/trainer-profile-page/trainer-profile-page.component';
import { CreateScheduleFromTemplateComponent } from './page-components/create-schedule-from-template/create-schedule-from-template.component';

const routes: Routes = [
  {
    path: '',
    component: PublicLayoutPage,
    children: [
      { path: '', redirectTo: 'login', pathMatch: 'full' },
      { path: 'login', component: LoginComponent },
      { path: 'register', component: RegisterComponent },
    ]
  },

  {
    path: 'app',
    component: PrivateLayoutPage,
    canActivate: [AuthGuard],
    children: [
      { path: 'home', component: HomeComponent },
      { path: 'schedule-page', component: SchedulePageComponent, data: { role: 'Trainee' } },
      { path: 'schedule-template-page', component: ScheduleTemplateComponent, data: { role: 'Trainer' } },
      { path: 'exercise-type-page', component: ExerciseTypePageComponent, data: { role: 'Trainer' } },
      { path: 'exercise-page', component: ExercisePageComponent, data: { role: 'Trainer' } },
      { path: 'trainers', component: TrainersListPageComponent, data: { role: 'Trainee' } },
      { path: 'trainers/:id', component: TrainerProfilePageComponent, data: { role: 'Trainee' } },
      { path: 'schedule/from-template/:templateId', component: CreateScheduleFromTemplateComponent, data: {role: 'Trainee'}}
    ]
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})

export class AppRoutingModule { }
