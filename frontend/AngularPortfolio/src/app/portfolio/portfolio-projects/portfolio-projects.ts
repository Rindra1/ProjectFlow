import { inject, Component } from '@angular/core';
import { AsyncPipe, JsonPipe } from '@angular/common';
import { PortfolioService } from '../../services/portfolio.service';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';

@Component({
  selector: 'app-portfolio-projects',
  imports: [AsyncPipe, CardModule, ButtonModule],
  standalone : true,
  templateUrl: './portfolio-projects.html',
  styleUrl: './portfolio-projects.scss',
})
export class PortfolioProjects {
  private portfolioService = inject(PortfolioService); 
  portfolio$ = this.portfolioService.portfolio$;
}
