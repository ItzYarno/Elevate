import { createBrowserRouter, RouterProvider } from 'react-router-dom';
import './App.css'
import RootLayout from './Components/Layouts/RootLayout';
import Home from './Pages/Home';
import Projects from './Pages/Projects';
import { useAuth } from 'react-oidc-context';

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
      }
    ],
  },
]);

export default function App() {
  const { 
    isAuthenticated, 
    isLoading,
    signinRedirect,
    signoutRedirect, 
    user 
  } = useAuth();

  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-screen">
        <div className="text-xl text-gray-600">Loading...</div>
      </div>
    );
  }

  if (!isAuthenticated) {
    return (
      <div className="flex items-center justify-center h-screen bg-linear-to-br from-indigo-500 to-purple-600">
        <div className="bg-white rounded-lg shadow-2xl p-8 max-w-md w-full mx-4">
          <div className="text-center">
            <h1 className="text-4xl font-bold text-gray-800 mb-2">Elevate</h1>
            <p className="text-gray-600 mb-8">Track your climbing progress</p>
            
            <button
              className="w-full px-6 py-3 bg-indigo-600 text-white font-semibold rounded-lg
                       hover:bg-indigo-700 transition-colors shadow-lg
                       focus:outline-none focus:ring-4 focus:ring-indigo-300
                       animate-pulse"
              onClick={() => signinRedirect()}
            >
              Sign In to Continue
            </button>
            
            <p className="text-sm text-gray-500 mt-6">
              Please authenticate to access your climbing projects
            </p>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-background">
      {/* <header className="bg-white shadow-md">
        <div className="container mx-auto px-4 py-4 flex items-center justify-between">
          <h1 className="text-2xl font-bold text-gray-800">
            Elevate
          </h1>
          
          <div className="flex items-center gap-4">
            {user?.profile && (
              <span className="text-sm text-gray-600">
                Welcome, {user.profile.name || user.profile.sub}
              </span>
            )}
            
            <button
              className="px-4 py-2 rounded-md font-medium transition-colors
                       border border-indigo-600 text-indigo-600
                       hover:bg-indigo-600 hover:text-white
                       focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:ring-offset-2"
              onClick={() => signoutRedirect()}
              aria-label="Logout"
            >
              Logout
            </button>
          </div>
        </div>
      </header> */}

      <main>
        <RouterProvider router={browserRouter} />
      </main>
    </div>
  );
}