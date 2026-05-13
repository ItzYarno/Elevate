import type { ReactNode } from 'react';
import { useAdminRedirect } from '../../Hooks/useAdminRedirect';

interface AdminLocationGuardProps {
  children: ReactNode;
}

export function AdminLocationGuard({ children }: AdminLocationGuardProps) {
  useAdminRedirect();
  return <>{children}</>;
}
