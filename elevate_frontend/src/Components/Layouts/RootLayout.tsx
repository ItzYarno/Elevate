import { Outlet } from "react-router-dom"
import Navbar from "../Navigation/Navbar"

export default function RootLayout() {
  return (
    <div className="h-screen w-full flex overflow-hidden">
      {/* Sidebar */}
      <Navbar />
      {/* Main content */}
      <main className="flex-1 overflow-y-auto">
        <Outlet />
      </main>
    </div>
  )
}
