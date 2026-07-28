import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { AsyncPipe, JsonPipe } from '@angular/common';
import { PortfolioService } from '../../services/portfolio.service';
import {ChartModule} from 'primeng/chart';
import { ProjectFlowDto } from '../../models/dto/project-flow.dto';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';


@Component({
  selector: 'app-portfolio-contact',
  templateUrl: './portfolio-contact.html',
  styleUrl: './portfolio-contact.scss',
    standalone: true,
    imports: [ChartModule,AsyncPipe, TableModule,TagModule]
})
export class PortfolioContact {
  readonly cdr = inject(ChangeDetectorRef);
  selectedFile!: File;
  readonly portfolioService = inject(PortfolioService);
  data: any;
  options: any;
  project : ProjectFlowDto[] = [];
  cols = [
  { field: 'taskCode', header: 'Code' },
  { field: 'description', header: 'Description' },
  { field: 'duration', header: 'Durée' },
  { field: 'earlyFinish', header: 'Fin +' },
  { field: 'lateFinish', header: 'Fin -' },
  { field: 'freeFloat', header: 'Marge libre' },
  { field: 'totalFloat', header: 'Marge totale' },
  { field: 'predecessors', header: 'Prédécesseurs' },
  { field: 'status', header: 'État' }
];

onFileSelected(event: Event) {

  const input = event.target as HTMLInputElement;
  

  if (input.files && input.files.length > 0) {

    this.selectedFile = input.files[0];

    this.portfolioService.UploadFile(this.selectedFile)
      .subscribe({
        next: (result) => {

          console.log(result);

          this.createChart(result);
          this.project = result;
          this.cdr.markForCheck();
        },
        error: err => console.error(err)
      });
  }
}

private createPlanningDataset(tasks : ProjectFlowDto[]){

}

private createFloatDataset(tasks : ProjectFlowDto[]){
  
}

private taskLabel(task: ProjectFlowDto): string {
    return `${task.description} (${task.taskCode})`;
}

createChart(tasks: ProjectFlowDto[]) {

  this.data = {
    labels: tasks.map(t => `${t.description} (${t.taskCode})`),
    datasets: [
      {
        label: 'Planification',
        data: tasks.map(t => ({
          x: [t.earlyFinish - t.duration, t.earlyFinish],
          y: `${t.description} (${t.taskCode})`
        })),
        backgroundColor: tasks.map(t =>
          t.totalFloat === 0 ? '#ff0000' : '#7b2cff'
        ),
        grouped: false,
        barThickness: 20
      },
      {
      label: 'Marge libre',
      data: tasks
        .filter(t => t.freeFloat > 0)
        .map(t => ({
          x: [t.earlyFinish, t.earlyFinish + t.freeFloat],
          y: `${t.description} (${t.taskCode})`
        })),
      backgroundColor: '#4caf50',
      grouped: false,
      barThickness: 20
    }
    ]
  };

  this.options = {
    indexAxis: 'y',

    responsive: true,

    parsing: {
      xAxisKey: 'x',
      yAxisKey: 'y'
    },

    scales: {
      x: {
        title: {
          display: true,
          text: 'Temps'
        }
      },
      y: {
        title: {
          display: true,
          text: 'Tâches'
        }
      }
    },

    plugins: {
      legend: {
        display: false
      }
    }
  };
}
}