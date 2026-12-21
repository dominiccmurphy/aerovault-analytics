import { useCallback, useEffect, useState } from 'react';
import { BrowserRouter, Routes, Route, NavLink, useLocation } from 'react-router-dom';
import './App.css';
import {
  type AirlineAirspace,
  type CountryAirspace,
  type AircraftModel,
} from './types/aviation';
import { DashboardPage } from './pages/DashboardPage';
import { AnalyticsPage } from './pages/AnalyticsPage';
import { AirlineDetailPage } from './pages/AirlineDetailPage';
import { ManageAircraftPage } from './pages/ManageAircraftPage';
import { AircraftFormPage } from './pages/AircraftFormPage';
import { AuditLogPage } from './pages/AuditLogPage';
import { LiveMapPage } from './pages/LiveMapPage';

export type RadarConnectionStatus = 'connecting' | 'live' | 'error';

function App() {
  
  const location = useLocation();
  const isRadarPage = location.pathname === '/radar';

  // 1. State variables go first
  const [airlines, setAirlines] = useState<AirlineAirspace[]>([]);
  const [countries, setCountries] = useState<CountryAirspace[]>([]);
  const [aircraftModels, setAircraftModels] = useState<AircraftModel[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  // Live Radar SSE status state
  const [radarStatus, setRadarStatus] = useState<RadarConnectionStatus>('connecting');
  const [lastRadarUpdated, setLastRadarUpdated] = useState<Date | null>(null);

  const handleRadarStatusChange = useCallback(
    (status: RadarConnectionStatus, updatedAt?: Date) => {
      setRadarStatus(status);
      if (updatedAt) {
        setLastRadarUpdated(updatedAt);
      }
    },
    []
  );

  const handleCommercialSaved = (updatedModel: AircraftModel) => {
    setAircraftModels((prev) =>
      prev.map((item) => (item.modelId === updatedModel.modelId ? updatedModel : item))
    );
  };

  const handleAircraftDeleted = (modelId: number) => {
    setAircraftModels((prev) =>
      prev.map((item) =>
        item.modelId === modelId
          ? {
              ...item,
              passengerCapacity: null,
              priceMillionsUsd: null,
              costPerSeatMillionsUsd: null,
            }
          : item
      )
    );
  };

  useEffect(() => {
    const baseUrl = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

    Promise.all([
      fetch(`${baseUrl}/airspace/airlines`).then((res) => res.json()),
      fetch(`${baseUrl}/airspace/countries`).then((res) => res.json()),
      fetch(`${baseUrl}/aircraft`).then((res) => res.json()),
    ])
      .then(([airlinesData, countriesData, aircraftData]) => {
        setAirlines(airlinesData);
        setCountries(countriesData);
        setAircraftModels(aircraftData);
        setLoading(false);
      })
      .catch((err) => {
        setError(`Failed to load airspace data: ${err.message}`);
        setLoading(false);
      });
  }, []);

  
  const renderStatusPill = () => {
    if (radarStatus === 'live') {
      return (
        <span className="status-pill" title={lastRadarUpdated ? `Last tick: ${lastRadarUpdated.toLocaleTimeString()}` : undefined}>
          ● Live Airspace Feed{lastRadarUpdated ? ` (${lastRadarUpdated.toLocaleTimeString()})` : ''}
        </span>
      );
    }
    if (radarStatus === 'error') {
      return (
        <span className="status-pill" style={{ color: '#fca5a5', borderColor: 'rgba(239, 68, 68, 0.4)' }}>
          ● Feed Reconnecting...
        </span>
      );
    }
    return <span className="status-pill">● Connecting Radar...</span>;
  };


  return (
    <div className="dashboard-container">
      <header className="top-header">
        <h1 className="brand-title">AeroVault Analytics</h1>

        {/* Horizontal Menu Buttons */}
        <nav className="nav-links">
          <NavLink to="/" end className="nav-link">
            Operations Table
          </NavLink>
          <NavLink to="/analytics" className="nav-link">
            Visual Analytics
          </NavLink>
          <NavLink to="/manage" className="nav-link">
            Manage Fleet
          </NavLink>
          <NavLink to="/audit" className="nav-link">
            Audit Log
          </NavLink>
          <NavLink to="/radar" className="nav-link">
            Live Radar
          </NavLink>
        </nav>
      
        {isRadarPage && renderStatusPill()}
      </header>

      {error && <div className="error-banner">{error}</div>}

      {/* SPA Route Switcher */}
      <Routes>
        <Route path="/audit" element={<AuditLogPage />} />
        <Route
          path="/"
          element={
            <DashboardPage
              airlines={airlines}
              countries={countries}
              aircraftModels={aircraftModels}
              loading={loading}
            />
          }
        />
        <Route
          path="/analytics"
          element={
            <AnalyticsPage
              airlines={airlines}
              countries={countries}
              aircraftModels={aircraftModels}
              loading={loading}
            />
          }
        />
        <Route
          path="/airlines/:icaoCode"
          element={<AirlineDetailPage />}
        />

        <Route
          path="/manage"
          element={
            <ManageAircraftPage
              aircraftModels={aircraftModels}
              loading={loading}
              onAircraftDeleted={handleAircraftDeleted}
            />
          }
        />

        {/* CREATE mode: id from useParams() will be undefined */}
        <Route
          path="/manage/new/:id"
          element={<AircraftFormPage items={aircraftModels} onSaved={handleCommercialSaved} />}
        />

        {/* EDIT mode: id from useParams() will be the record's ID string */}
        <Route
          path="/manage/edit/:id"
          element={<AircraftFormPage items={aircraftModels} onSaved={handleCommercialSaved} />}
        />
        <Route path="/radar" element={<LiveMapPage onStatusChange={handleRadarStatusChange} />} />
      </Routes>
    </div>
  );
}

export default App
