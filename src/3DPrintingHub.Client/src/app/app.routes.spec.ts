import { routes } from './app.routes';

describe('app routes', () => {
  it('lazy-loads each feature without authentication guards', () => {
    const featurePaths = ['clients', 'dashboard', 'filaments', 'models', 'print-jobs', 'sales', 'settings', 'stocked'];
    const featureRoutes = routes.filter(route => featurePaths.includes(route.path ?? ''));

    expect(featureRoutes).toHaveLength(featurePaths.length);
    expect(featureRoutes.every(route => route.loadChildren && !route.canActivate)).toBe(true);
    expect(routes.some(route => route.loadChildren && route.path === '')).toBe(false);
    expect(routes.some(route => ['login', 'register'].includes(route.path ?? ''))).toBe(false);
    expect(routes.find(route => route.path === '' && route.redirectTo)).toEqual({
      path: '',
      redirectTo: 'dashboard',
      pathMatch: 'full'
    });
  });
});
