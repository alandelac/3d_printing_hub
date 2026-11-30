import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'clients', /* c8 ignore next */ loadChildren: () => import('./features/clients/clients-routing').then(module => module.routes) },
  { path: 'dashboard', /* c8 ignore next */ loadChildren: () => import('./features/dashboard/dashboard-routing').then(module => module.routes) },
  { path: 'filaments', /* c8 ignore next */ loadChildren: () => import('./features/filaments/filaments-routing').then(module => module.routes) },
  { path: 'models', /* c8 ignore next */ loadChildren: () => import('./features/models/models-routing').then(module => module.routes) },
  { path: 'print-jobs', /* c8 ignore next */ loadChildren: () => import('./features/print-jobs/print-jobs-routing').then(module => module.routes) },
  { path: 'sales', /* c8 ignore next */ loadChildren: () => import('./features/sales/sales-routing').then(module => module.routes) },
  { path: 'settings', /* c8 ignore next */ loadChildren: () => import('./features/settings/settings-routing').then(module => module.routes) },
  { path: 'stocked', /* c8 ignore next */ loadChildren: () => import('./features/stocked/stocked-routing').then(module => module.routes) },
];


