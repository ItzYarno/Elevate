import { useEffect } from 'react';
import { useAuth } from 'react-oidc-context';
import { useNavigate } from 'react-router-dom';

export function useAdminRedirect() {
  const { user, isAuthenticated } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    if (isAuthenticated && user) {
      // Controleer of de gebruiker een admin rol of elevate.api.write claim heeft
      const roles = user.profile?.role || user.profile?.roles || [];
      const isAdmin = Array.isArray(roles)
        ? roles.includes('Admin')
        : roles === 'Admin';

      // Controleer op elevate.api.write claim (kan in 'scope' of 'scp' zitten)
      const scopes = user.profile?.scope || user.profile?.scp || '';
      const hasWriteClaim = typeof scopes === 'string'
        ? scopes.split(' ').includes('elevate.api.write')
        : Array.isArray(scopes)
          ? scopes.includes('elevate.api.write')
          : false;

      if (isAdmin || hasWriteClaim) {
        navigate('/admin', { replace: true });
      }
    }
  }, [isAuthenticated, user, navigate]);
}
