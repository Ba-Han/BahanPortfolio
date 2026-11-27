import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { ContactService } from '../../../core/services/contact';
import { ContactRequest } from '../../../core/models/contact-request';

@Component({
  selector: 'app-contact',
  imports: [
    FormsModule,
    RouterLink
  ],
  templateUrl: './contact.html',
  styleUrl: './contact.scss',
})
export class Contact {

  name = signal('');
  email = signal('');
  subject = signal('');
  message = signal('');
  phone = signal('');

  isSubmitting = signal(false);
  submitted = signal(false);
  errorMessage = signal('');

  formSubmitted = signal(false);

  constructor(
    private contactService: ContactService
  ) {
  }

  submitForm(form: NgForm): void {

    this.formSubmitted.set(true);
    this.errorMessage.set('');
    
    // Stop if the form is invalid
    if (form.invalid) {
      return;
    }

    this.isSubmitting.set(true);

    const request: ContactRequest = {
      name: this.name().trim(),
      email: this.email().trim(),
      phone: this.phone().trim(),
      subject: this.subject().trim(),
      message: this.message().trim()
    };

    this.contactService
      .sendMessage(request)
      .subscribe({

        next: () => {

          this.isSubmitting.set(false);
          this.submitted.set(true);

          this.resetForm(form);
        },

        error: (error) => {

          this.isSubmitting.set(false);

          console.error('Failed to send contact message:', error);

          const emailError = error.error?.errors?.Email?.[0];

          if (emailError) {
            this.errorMessage.set(emailError);
          } else {
            this.errorMessage.set('Sorry, something went wrong while sending your message. Please try again.');
          }
        }

      });
  }

  private resetForm(form: NgForm): void {

    this.name.set('');
    this.email.set('');
    this.phone.set('');
    this.subject.set('');
    this.message.set('');

    form.resetForm();

    this.formSubmitted.set(false);
  }
}
