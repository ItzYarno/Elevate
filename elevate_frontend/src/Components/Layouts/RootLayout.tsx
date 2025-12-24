import { Outlet } from "react-router-dom"
import Navbar from "../Navigation/Navbar"

export default function RootLayout() {
  return (
    <div className="min-h-screen w-full flex">
      {/* Sidebar */}
      <Navbar />
      {/* Main content */}
      <main className="flex-1 overflow-y-auto">
        <Outlet />
      </main>
    </div>
  )
}
