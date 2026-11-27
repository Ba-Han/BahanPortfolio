import { Component, OnInit, signal, computed } from '@angular/core';
import { ContactService } from '../../../core/services/contact';
import { ContactRequest } from '../../../core/models/contact-request';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-messages',
  imports: [
    DatePipe,
    RouterLink
  ],
  templateUrl: './messages.html',
  styleUrl: './messages.scss',
})
export class Messages implements OnInit {

  messages = signal<ContactRequest[]>([]);

  isLoading = signal(false);
  errorMessage = signal('');

  // Search and filter
  searchTerm = signal('');
  selectedFilter = signal<'all' | 'unread' | 'read'>('all');

  // Filtered messages
  filteredMessages = computed(() => {

    const messages = this.messages();

    const search = this.searchTerm()
      .trim()
      .toLowerCase();

    const filter = this.selectedFilter();

    return messages.filter(message => {

      // -------------------------
      // Search
      // -------------------------

      const matchesSearch =
        !search ||
        message.name.toLowerCase().includes(search) ||
        message.email.toLowerCase().includes(search) ||
        message.subject.toLowerCase().includes(search);


      // -------------------------
      // Read / Unread filter
      // -------------------------

      const matchesFilter =
        filter === 'all' ||
        (filter === 'unread' && !message.isRead) ||
        (filter === 'read' && message.isRead);


      return matchesSearch && matchesFilter;

    });

  });


  constructor(
    private adminContactService: ContactService
  ) {
  }


  ngOnInit(): void {
    this.loadMessages();
  }


  loadMessages(): void {

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.adminContactService
      .getMessages()
      .subscribe({

        next: (messages) => {

          this.messages.set(messages);

          this.isLoading.set(false);

        },

        error: (error) => {

          console.error(
            'Failed to load contact messages:',
            error
          );

          this.isLoading.set(false);

          this.errorMessage.set(
            'Unable to load messages. Please try again.'
          );

        }

      });

  }


  setFilter(
    filter: 'all' | 'unread' | 'read'
  ): void {

    this.selectedFilter.set(filter);

  }


  clearSearch(): void {

    this.searchTerm.set('');

  }

}