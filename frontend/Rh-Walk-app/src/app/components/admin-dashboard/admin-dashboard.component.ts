import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { DashboardService } from '../../services/dashboard.service';
import { CooperativeService } from '../../services/cooperative.service';
import { MatCardModule } from '@angular/material/card';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrls: ['./admin-dashboard.component.css']
})
export class AdminDashboardComponent implements OnInit {
  stats: any = null;
  pendingCooperatives: any[] = [];
  isLoading = true;

  constructor(
    private dashboardService: DashboardService,
    private cooperativeService: CooperativeService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadStats();
    this.loadPending();
  }

  loadStats(): void {
    this.isLoading = true;
    this.dashboardService.getStats().subscribe({
      next: (data: any) => { this.stats = data; this.isLoading = false; },
      error: (err: any) => {
        console.error(err);
        this.isLoading = false;
        this.snackBar.open('Accès refusé : réservé aux administrateurs.', 'Fermer', { duration: 4000 });
      }
    });
  }

  loadPending(): void {
    this.cooperativeService.getAllCooperatives().subscribe({
      next: (data: any[]) => {
        this.pendingCooperatives = data.filter((c: any) => !c.isValidated);
      },
      error: (err: any) => console.error(err)
    });
  }

  validate(coop: any): void {
    this.cooperativeService.validateCooperative(coop.id, true).subscribe({
      next: () => {
        this.snackBar.open(`${coop.name} a été validée !`, 'Fermer', { duration: 3000 });
        this.loadStats();
        this.loadPending();
      },
      error: (err: any) => {
        console.error(err);
        this.snackBar.open('Erreur lors de la validation.', 'Fermer', { duration: 3000 });
      }
    });
  }

  // Calcule la largeur d'une barre pour les graphiques
  barWidth(count: number, list: any[]): string {
    const max = Math.max(...list.map(i => i.count), 1);
    return (count / max) * 100 + '%';
  }

  viewCooperative(id: string): void {
    this.router.navigate(['/cooperatives', id]);
  }
}