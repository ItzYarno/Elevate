import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.tsx'
import type { UserManagerSettings } from 'oidc-client-ts';
import { AuthProvider } from 'react-oidc-context';

const settings: UserManagerSettings  = {
  authority: import.meta.env.VITE_BASEURL_IS,
  client_id: "webapp-client",
  redirect_uri: import.meta.env.VITE_FRONTEND_BASE_URL,
  response_type: "code",
  scope: "openid profile roles elevate.api.read",
  monitorSession: true,
};

const onSigninCallback = (): void => {
  window.history.replaceState({},
    document.title,
    window.location.pathname);
};

createRoot(document.getElementById('root')!).render(

  <StrictMode>
    <AuthProvider {...settings}
      onSigninCallback={onSigninCallback}>
      <App />
    </AuthProvider>
  </StrictMode>
)