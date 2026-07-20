import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { CooperativeService } from '../../services/cooperative.service';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-cooperatives',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule
  ],
  templateUrl: './cooperatives.component.html',
  styleUrls: ['./cooperatives.component.css']
})
export class CooperativesComponent implements OnInit {
  cooperatives: any[] = [];
  searchCity: string = '';
  isLoading = false;

  constructor(
    private cooperativeService: CooperativeService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCooperatives();
  }

  loadCooperatives(): void {
    this.isLoading = true;
    const filterOn = this.searchCity ? 'City' : undefined;
    const filterQuery = this.searchCity || undefined;

    this.cooperativeService.getAllCooperatives(filterOn, filterQuery).subscribe({
next: (data: any) => {
        this.cooperatives = data;
        this.isLoading = false;
      },
error: (err: any) => {        console.error('Erreur de chargement des coopératives :', err);
        this.isLoading = false;
      }
    });
  }

  onSearch(): void {
    this.loadCooperatives();
  }

  viewDetails(id: string): void {
    this.router.navigate(['/cooperatives', id]);
  }

  onClear(): void {
  this.searchCity = '';
  this.loadCooperatives();
}
}