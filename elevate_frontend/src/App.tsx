import { createBrowserRouter, RouterProvider } from 'react-router-dom';
import './App.css'
import RootLayout from './Components/Layouts/RootLayout';
import Home from './Pages/Home';

const browserRouter = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      {
        path: "/",
        element: <Home />,
      }
    ],
  },
]);

export default function App() {
  return (
    <RouterProvider router={browserRouter} />
  )
}