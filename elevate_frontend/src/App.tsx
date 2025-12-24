import { createBrowserRouter, RouterProvider } from 'react-router-dom';
import './App.css'
import RootLayout from './Components/Layouts/RootLayout';
import Home from './Pages/Home';
import Projects from './Pages/Projects';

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
        element: <Projects/>
      }
    ],
  },
]);

export default function App() {
  return (
    <RouterProvider router={browserRouter} />
  )
}