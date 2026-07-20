import { Component, OnInit, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CooperativeService } from '../../services/cooperative.service';
import { ProductService } from '../../services/product.service';
import { ReviewService } from '../../services/review.service';
import { AuthService } from '../../services/auth.service';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ContactService } from '../../services/contact.service';
import * as L from 'leaflet';

@Component({
  selector: 'app-cooperative-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, MatButtonModule, MatCardModule],
  templateUrl: './cooperative-detail.component.html',
  styleUrls: ['./cooperative-detail.component.css']
})
export class CooperativeDetailComponent implements OnInit,AfterViewInit {
  cooperative: any = null;
  products: any[] = [];
  reviews: any[] = [];
  averageRating = 0;
  reviewCount = 0;
  isLoading = true;
  private map: any;

  // Formulaire d'avis
  newRating = 5;
  newComment = '';
   contactType = 'Achat';
  contactMessage = '';
  contactTypes = ['Achat', 'Visite', 'Partenariat', 'Export'];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private cooperativeService: CooperativeService,
    private productService: ProductService,
    private reviewService: ReviewService,
    public authService: AuthService,
    private snackBar: MatSnackBar,
    private contactService: ContactService,
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadCooperative(id);
      this.loadProducts(id);
      this.loadReviews(id);
    }
  }
ngAfterViewInit(): void {

    setTimeout(() => this.initMap(), 800);  
  }
initMap(): void {
    if (!this.cooperative || !this.cooperative.latitude || !this.cooperative.longitude) return;
    if (this.map) return;

    const lat = this.cooperative.latitude;
    const lng = this.cooperative.longitude;

    const container = document.getElementById('coop-map');
    if (!container || container.offsetHeight === 0) {
      // Le conteneur n'est pas prêt, on réessaie
      setTimeout(() => this.initMap(), 300);
      return;
    }

    this.map = L.map('coop-map').setView([lat, lng], 13);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap',
      maxZoom: 19
    }).addTo(this.map);

    const icon = L.icon({
      iconUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/images/marker-icon.png',
      shadowUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/images/marker-shadow.png',
      iconSize: [25, 41],
      iconAnchor: [12, 41]
    });

    L.marker([lat, lng], { icon })
      .addTo(this.map)
      .bindPopup(`<b>${this.cooperative.name}</b><br>${this.cooperative.city}`)
      .openPopup();

    setTimeout(() => {
      this.map.invalidateSize();
      this.map.setView([lat, lng], 13);
    }, 500);
  }
//   initMap(): void {
//     if (!this.cooperative || !this.cooperative.latitude || !this.cooperative.longitude) {
//       return;
//     }

//     // Évite de recréer la carte
//     if (this.map) {
//       return;
//     }

//     const lat = this.cooperative.latitude;
//     const lng = this.cooperative.longitude;
  

//     this.map = L.map('coop-map').setView([lat, lng], 13);

//     L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
//       attribution: '© OpenStreetMap'
//     }).addTo(this.map);

//     // Icône du marqueur (corrige un bug connu de Leaflet avec Angular)
//     const icon = L.icon({
//       iconUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/images/marker-icon.png',
//       shadowUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/images/marker-shadow.png',
//       iconSize: [25, 41],
//       iconAnchor: [12, 41]
//     });

//     L.marker([lat, lng], { icon })
//       .addTo(this.map)
//       .bindPopup(`<b>${this.cooperative.name}</b><br>${this.cooperative.city}`)
//       .openPopup();
// L.marker([lat, lng], { icon })
//       .addTo(this.map)
//       .bindPopup(`<b>${this.cooperative.name}</b><br>${this.cooperative.city}`)
//       .openPopup();

//     // Recalcule la taille ET recentre sur les bonnes coordonnées
//     setTimeout(() => {
//       this.map.invalidateSize();
//       this.map.setView([lat, lng], 13);
//     }, 300);

//     setTimeout(() => {
//       this.map.invalidateSize();
//       this.map.setView([lat, lng], 13);
//     }, 1000);

//     setTimeout(() => {
//       this.map.invalidateSize();
//       this.map.setView([lat, lng], 13);
//     }, 2000);
  

//   }
loadCooperative(id: string): void {
    this.isLoading = true;
    this.cooperativeService.getCooperativeById(id).subscribe({
      next: (data: any) => {
        this.cooperative = data;
        this.isLoading = false;
        setTimeout(() => this.initMap(), 400); 
      },
      error: (err: any) => { console.error(err); this.isLoading = false; }
    });
  }

  loadProducts(cooperativeId: string): void {
    this.productService.getAllProducts().subscribe({
      next: (data: any[]) => {
        this.products = data.filter((p: any) => p.cooperative && p.cooperative.id === cooperativeId);
      },
      error: (err: any) => console.error(err)
    });
  }

  loadReviews(cooperativeId: string): void {
    this.reviewService.getReviews('Cooperative', cooperativeId).subscribe({
      next: (data: any[]) => { this.reviews = data; },
      error: (err: any) => console.error(err)
    });
    this.reviewService.getAverage('Cooperative', cooperativeId).subscribe({
      next: (data: any) => { this.averageRating = data.average; this.reviewCount = data.count; },
      error: (err: any) => console.error(err)
    });
  }

  submitReview(): void {
    if (!this.newComment.trim()) {
      this.snackBar.open('Veuillez écrire un commentaire.', 'Fermer', { duration: 3000 });
      return;
    }
    

    const reviewData = {
      rating: this.newRating,
      comment: this.newComment,
      targetType: 'Cooperative',
      targetId: this.cooperative.id
    };

    this.reviewService.addReview(reviewData).subscribe({
      next: () => {
        this.snackBar.open('Merci pour votre avis !', 'Fermer', { duration: 3000 });
        this.newComment = '';
        this.newRating = 5;
        this.loadReviews(this.cooperative.id);  // recharger
      },
      error: (err: any) => {
        console.error(err);
        this.snackBar.open('Erreur : vous devez être connecté pour laisser un avis.', 'Fermer', { duration: 4000 });
      }
    });
  }
sendContact(): void {
    if (!this.contactMessage.trim()) {
      this.snackBar.open('Veuillez écrire un message.', 'Fermer', { duration: 3000 });
      return;
    }

    const requestData = {
      type: this.contactType,
      message: this.contactMessage,
      cooperativeId: this.cooperative.id
    };

    this.contactService.sendRequest(requestData).subscribe({
      next: () => {
        this.snackBar.open('Votre demande a été envoyée à la coopérative !', 'Fermer', { duration: 3000 });
        this.contactMessage = '';
        this.contactType = 'Achat';
      },
      error: (err: any) => {
        console.error(err);
        this.snackBar.open('Erreur : vous devez être connecté pour envoyer une demande.', 'Fermer', { duration: 4000 });
      }
    });
  }
  goBack(): void {
    this.router.navigate(['/cooperatives']);
  }
}