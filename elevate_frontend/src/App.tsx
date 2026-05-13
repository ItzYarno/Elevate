import { createBrowserRouter, RouterProvider } from 'react-router-dom';
import './App.css'
import { AuthGuard } from './Components/Auth/AuthGuard';
import { LocationGuard } from './Components/Auth/LocationGuard';
import RootLayout from './Components/Layouts/RootLayout';
import Home from './Pages/Home';
import Projects from './Pages/Projects';
import Locations from './Pages/Locations';

import { ToastProvider } from './Context/ToastContext';
import ToastContainer from './Components/General/Toast/ToastContainer';
import AdminDashboard from './Pages/AdminDashboard';


function AdminGuard({ children }: { children: React.ReactNode }) {
  return <>{children}</>;
}


const browserRouter = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      {
        path: "/",
        element: <Home />,
      },
      {
        path: "/projects",
        element: <Projects />
      },
      {
        path: "/locations",
        element: <Locations />
      },
      {
        path: "/admin",
        element: (
          <AdminGuard>
            <AdminDashboard />
          </AdminGuard>
        ),
      }
    ],
  },
]);

export default function App() {
  return (
    <ToastProvider>
      <ToastContainer />
        <AuthGuard>
          <LocationGuard>
            <div className="min-h-screen bg-background">
              <main>
                <RouterProvider router={browserRouter} />
              </main>
            </div>
          </LocationGuard>
        </AuthGuard>
    </ToastProvider>
  );
}