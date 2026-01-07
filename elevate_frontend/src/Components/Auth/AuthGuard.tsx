import { useAuth } from 'react-oidc-context';
import Inlog from '../../Pages/Inlog';
import LoadingView from '../Layouts/Feedbacks/LoadingView';

interface AuthGuardProps {
  children: React.ReactNode;
}

export function AuthGuard({ children }: AuthGuardProps) {
  const {
    isAuthenticated,
    isLoading,
    signinRedirect
  } = useAuth();

  if (isLoading) {
    return (
      <div className="h-screen w-full flex items-center justify-center bg-background">
        <LoadingView />
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Inlog onClick={() => signinRedirect()} />;
  }

  return <>{children}</>;
}
