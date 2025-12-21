import { Outlet } from "react-router-dom"
import Navbar from "../Navigation/Navbar"

export default function RootLayout() {
  return (
    <div className="min-h-screen w-full flex ">
      {/* Sidebar */}
      <Navbar />
      {/* Main content */}
      <main className="overflow-y-auto p-6">
        <Outlet />
      </main>
    </div>
  )
}
