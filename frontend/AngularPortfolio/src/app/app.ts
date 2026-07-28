import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { PortfolioHome } from "./portfolio/portfolio-home/portfolio-home";
import { PortfolioAbout } from "./portfolio/portfolio-about/portfolio-about";
import { PortfolioProjects } from "./portfolio/portfolio-projects/portfolio-projects";
import { PortfolioExperience } from "./portfolio/portfolio-experience/portfolio-experience";
import { PortfolioService } from "./portfolio/portfolio-service/portfolio-service";
import { PortfolioContact } from "./portfolio/portfolio-contact/portfolio-contact";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, PortfolioHome, PortfolioAbout, PortfolioProjects, PortfolioExperience, PortfolioService, PortfolioContact],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('AngularPortfolio');
}
