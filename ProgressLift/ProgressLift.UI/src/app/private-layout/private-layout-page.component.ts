import { Component } from '@angular/core';
import { NavbarComponent } from '../navbar/navbar.component';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-private-layout-page',
  standalone: true,
  imports: [
    NavbarComponent,
    RouterModule,
  ],
  templateUrl: './private-layout-page.component.html',
  styleUrls: ['./private-layout-page.component.css']
})

export class PrivateLayoutPage { }
