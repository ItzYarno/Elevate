import { Link, useLocation } from 'react-router-dom';

// Solar Icon Components
const HomeIcon = () => (
  <svg style={{ width: '20px', height: '20px' }} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M2 12.2039C2 9.91549 2 8.77128 2.5192 7.82274C3.0384 6.87421 3.98695 6.28551 5.88403 5.10813L7.88403 3.86687C9.88939 2.62229 10.8921 2 12 2C13.1079 2 14.1106 2.62229 16.116 3.86687L18.116 5.10812C20.0131 6.28551 20.9616 6.87421 21.4808 7.82274C22 8.77128 22 9.91549 22 12.2039V13.725C22 17.6258 22 19.5763 20.8284 20.7881C19.6569 22 17.7712 22 14 22H10C6.22876 22 4.34315 22 3.17157 20.7881C2 19.5763 2 17.6258 2 13.725V12.2039Z" strokeLinecap="round"/>
    <path d="M15 18H9" strokeLinecap="round"/>
  </svg>
);

const MapIcon = () => (
  <svg style={{ width: '20px', height: '20px' }} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M12 6H12.01M9 20L3 17V4L9 7M9 20L15 17M9 20V7M15 17L21 20V7L15 4M15 17V4M9 7L15 4" strokeLinecap="round" strokeLinejoin="round"/>
  </svg>
);

const TrophyIcon = () => (
  <svg style={{ width: '20px', height: '20px' }} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M5.75 3.5H18.25C19.0784 3.5 19.75 4.17157 19.75 5V7.5C19.75 9.98528 17.7353 12 15.25 12H15.1429M8.75 12H8.85714M15.1429 12C14.3299 15.5 12 17 12 17M15.1429 12H8.85714M8.85714 12C9.67009 15.5 12 17 12 17M12 17V20M12 20H15M12 20H9M4.75 6C4.75 6 4.25 6.5 4.25 8C4.25 9.5 5.25 10 5.25 10M19.25 6C19.25 6 19.75 6.5 19.75 8C19.75 9.5 18.75 10 18.75 10" strokeLinecap="round" strokeLinejoin="round"/>
  </svg>
);

const RouteIcon = () => (
  <svg style={{ width: '20px', height: '20px' }} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M9 5H7C5.89543 5 5 5.89543 5 7V19C5 20.1046 5.89543 21 7 21H17C18.1046 21 19 20.1046 19 19V7C19 5.89543 18.1046 5 17 5H15" strokeLinecap="round"/>
    <rect x="9" y="3" width="6" height="4" rx="1" strokeLinecap="round"/>
    <path d="M9 12L11 14L15 10" strokeLinecap="round" strokeLinejoin="round"/>
  </svg>
);

const ChartIcon = () => (
  <svg style={{ width: '20px', height: '20px' }} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M3 3V21M3 21H21M3 21L9.5 14.5L13.5 18.5L21 11" strokeLinecap="round" strokeLinejoin="round"/>
  </svg>
);

const UserIcon = () => (
  <svg style={{ width: '20px', height: '20px' }} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
    <circle cx="12" cy="8" r="4" strokeLinecap="round"/>
    <path d="M5 20C5 16.6863 7.68629 14 11 14H13C16.3137 14 19 16.6863 19 20" strokeLinecap="round"/>
  </svg>
);

const navigation = [
  { name: 'Home', href: '/', icon: HomeIcon },
  { name: 'Locaties', href: '/locations', icon: MapIcon },
  { name: 'Projecten', href: '/projects', icon: TrophyIcon },
  { name: 'Routes', href: '/routes', icon: RouteIcon },
  { name: 'Sessies', href: '/sessions', icon: ChartIcon },
  { name: 'Profiel', href: '/profile', icon: UserIcon },
];

export default function SideNavbar() {
  const location = useLocation();

  const navStyles = {
    container: {
      display: 'flex',
      flexDirection: 'column' as const,
      width: '256px',
      height: '100vh',
      backgroundColor: '#111827',
      color: 'white',
    },
    header: {
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      height: '64px',
      backgroundColor: '#1f2937',
      borderBottom: '1px solid #374151',
    },
    title: {
      fontSize: '24px',
      fontWeight: 'bold',
      color: '#60a5fa',
    },
    nav: {
      flex: 1,
      padding: '24px 16px',
      display: 'flex',
      flexDirection: 'column' as const,
      gap: '8px',
    },
    footer: {
      padding: '16px',
      borderTop: '1px solid #374151',
    },
    footerContent: {
      display: 'flex',
      alignItems: 'center',
    },
    avatar: {
      width: '32px',
      height: '32px',
      backgroundColor: '#3b82f6',
      borderRadius: '50%',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
    },
    userInfo: {
      marginLeft: '12px',
    },
    userName: {
      fontSize: '14px',
      fontWeight: '500',
    },
    userEmail: {
      fontSize: '12px',
      color: '#9ca3af',
    },
  };

  const getLinkStyle = (isActive: boolean) => ({
    display: 'flex',
    alignItems: 'center',
    padding: '12px 16px',
    fontSize: '14px',
    fontWeight: '500',
    borderRadius: '8px',
    textDecoration: 'none',
    transition: 'all 0.2s',
    backgroundColor: isActive ? '#2563eb' : 'transparent',
    color: isActive ? 'white' : '#d1d5db',
  });

  return (
    <div style={navStyles.container}>
      {/* Logo/Header */}
      <div style={navStyles.header}>
        <h1 style={navStyles.title}>Elevate</h1>
      </div>

      {/* Navigation Links */}
      <nav style={navStyles.nav}>
        {navigation.map((item) => {
          const isActive = location.pathname === item.href;
          const Icon = item.icon;
          return (
            <Link
              key={item.name}
              to={item.href}
              style={getLinkStyle(isActive)}
              onMouseEnter={(e) => {
                if (!isActive) {
                  e.currentTarget.style.backgroundColor = '#1f2937';
                  e.currentTarget.style.color = 'white';
                }
              }}
              onMouseLeave={(e) => {
                if (!isActive) {
                  e.currentTarget.style.backgroundColor = 'transparent';
                  e.currentTarget.style.color = '#d1d5db';
                }
              }}
            >
              <Icon />
              <span style={{ marginLeft: '12px' }}>{item.name}</span>
            </Link>
          );
        })}
      </nav>

      {/* Footer */}
      <div style={navStyles.footer}>
        <div style={navStyles.footerContent}>
          <div style={navStyles.avatar}>
            <span style={{ fontSize: '14px', fontWeight: '600' }}>U</span>
          </div>
          <div style={navStyles.userInfo}>
            <p style={navStyles.userName}>User</p>
            <p style={navStyles.userEmail}>user@elevate.com</p>
          </div>
        </div>
      </div>
    </div>
  );
}
