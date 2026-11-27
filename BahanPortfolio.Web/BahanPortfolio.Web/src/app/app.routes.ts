import { Routes } from '@angular/router';
import { DatePipe } from '@angular/common';

import { PublicLayout } from './layouts/public-layout/public-layout';
import { AdminLayout } from './layouts/admin-layout/admin-layout';
import { adminGuard } from './core/guards/admin-guard';

export const routes: Routes = [
  {
    path: '',
    component: PublicLayout,
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./pages/public/home/home').then(
            m => m.Home
          )
      },
      {
        path: 'projects',
        loadComponent: () =>
          import('./pages/public/projects/projects').then(
            m => m.Projects
          )
      },
      {
      path: 'projects/:id',
      loadComponent: () =>
        import('./pages/public/project-detail/project-detail')
          .then(m => m.ProjectDetail)
      },
      {
        path: 'about',
        loadComponent: () =>
          import('./pages/public/about/about').then(
            m => m.About
          )
      },
      {
        path: 'contact',
        loadComponent: () =>
          import('./pages/public/contact/contact').then(
            m => m.Contact
          )
      }
    ]
  },

  {
    path: 'admin',
    component: AdminLayout,
    providers: [DatePipe],
    children: [
      {
        path: 'login',
        loadComponent: () =>
          import('./pages/admin/login/login').then(
            m => m.Login
          )
      },
      {
        path: 'dashboard',
        canActivate: [adminGuard],
        loadComponent: () =>
          import('./pages/admin/dashboard/dashboard')
            .then(m => m.Dashboard)
      },
      {
        path: 'projects',
        canActivate: [adminGuard],
        loadComponent: () =>
          import('./pages/admin/projects/projects').then(
            m => m.Projects
          )
      },
      {
        path: 'skills',
        canActivate: [adminGuard],
        loadComponent: () =>
          import('./pages/admin/skills/skills').then(
            m => m.Skills
          )
      },
      {
        path: 'messages',
        canActivate: [adminGuard],
        loadComponent: () =>
          import('./pages/admin/messages/messages')
            .then(m => m.Messages)
      },
      {
        path: 'messages/:id',
        canActivate: [adminGuard],
        loadComponent: () =>
          import('./pages/admin/message-detail/message-detail')
            .then(m => m.MessageDetail)
      },
      {
        path: 'settings',
        canActivate: [adminGuard],
        children: [
          {
            path: '',
            redirectTo: 'home',
            pathMatch: 'full'
          },
          {
            path: 'home',
            loadComponent: () =>
              import('./pages/admin/settings/settings').then(
                (m) => m.AdminSettings
              )
          }
        ]
      }
    ]
  },

  {
    path: '**',
    redirectTo: ''
  }
];