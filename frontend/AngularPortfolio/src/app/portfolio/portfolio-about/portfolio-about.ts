import { Component, inject, OnInit } from '@angular/core';
import { AsyncPipe, JsonPipe } from '@angular/common';
import { PortfolioService } from '../../services/portfolio.service';
import { AvatarModule } from 'primeng/avatar';

@Component({
  selector: 'app-portfolio-about',
  imports: [AsyncPipe, JsonPipe, AvatarModule],
  standalone: true,
  templateUrl: './portfolio-about.html',
  styleUrl: './portfolio-about.scss',
})
export class PortfolioAbout {
  private portfolioService = inject(PortfolioService);
  portfolio$ = this.portfolioService.portfolio$;
}
