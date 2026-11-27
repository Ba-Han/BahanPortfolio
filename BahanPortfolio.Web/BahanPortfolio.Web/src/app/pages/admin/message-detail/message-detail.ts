import { Component, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';

import { ContactService } from '../../../core/services/contact';
import { ContactRequest } from '../../../core/models/contact-request';

@Component({
  selector: 'app-message-detail',
  imports: [
    DatePipe,
    RouterLink
  ],
  templateUrl: './message-detail.html',
  styleUrl: './message-detail.scss',
})
export class MessageDetail implements OnInit {

  message = signal<ContactRequest | null>(null);

  isLoading = signal(false);
  errorMessage = signal('');
  showDeleteConfirmation = signal(false);
  isDeleting = signal(false);

  constructor(
    private route: ActivatedRoute,
    private adminContactService: ContactService,
    private router: Router
  ) {
  }

  ngOnInit(): void {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id) {

      this.errorMessage.set( 'Invalid message ID.');

      return;
    }

    this.loadMessage(id);
  }

  loadMessage(id: number): void {

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.adminContactService
      .getMessage(id)
      .subscribe({

        next: (message) => {

          this.message.set(message);

          if (!message.isRead && message.id !== undefined) {
            this.markAsRead(message.id);
          }

          this.isLoading.set(false);
        },

        error: (error) => {

          console.error('Failed to load contact message:', error);

          this.isLoading.set(false);

          if (error.status === 404) {

            this.errorMessage.set('The message could not be found.');

          } else {

            this.errorMessage.set('Unable to load the message. Please try again.');
              
          }
        }

      });
  }

  private markAsRead(id: number): void {

    this.adminContactService
      .markAsRead(id)
      .subscribe({
        next: () => {

          this.message.update((msg) => (msg ? { ...msg, isRead: true } : null));

        },
        error: (error) => {
          console.error('Failed to mark message as read:', error);
        }
      });

  }

  deleteMessage(): void {
    this.showDeleteConfirmation.set(true);
  }

  cancelDelete(): void {
    this.showDeleteConfirmation.set(false);
  }

  confirmDelete(): void {
    const message = this.message();

    if (!message || message.id === undefined) {
      return;
    }

    if (this.isDeleting()) {
      return;
    }

    this.isDeleting.set(true);
    this.errorMessage.set('');

    this.adminContactService
      .deleteMessage(message.id)
      .subscribe({

        next: () => {

          this.isDeleting.set(false);

          this.showDeleteConfirmation.set(false);

          this.router.navigate(['/admin/messages']);
        },

        error: (error) => {

          console.error('Failed to delete contact message:', error);

          this.isDeleting.set(false);

          this.errorMessage.set('Unable to delete the message. Please try again.');
        }

      });
  }

}
