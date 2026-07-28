import { inject, Component } from '@angular/core';
import { PortfolioService } from '../../services/portfolio.service'
import { AvatarModule } from 'primeng/avatar';
import { ButtonModule } from 'primeng/button';
import { AsyncPipe, JsonPipe } from '@angular/common';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';

@Component({
  selector: 'app-portfolio-home',
  imports: [
    AsyncPipe,
    JsonPipe,
    AvatarModule,
    ButtonModule,
    TagModule,
    CardModule],
  templateUrl: './portfolio-home.html',
  styleUrl: './portfolio-home.scss',
})
export class PortfolioHome {
  private portfolio = inject(PortfolioService);
  portfolio$ = this.portfolio.portfolio$; 
}
