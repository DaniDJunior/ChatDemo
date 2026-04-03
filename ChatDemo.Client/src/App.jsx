import { ThemeProvider, createTheme } from '@mui/material/styles';
import HomeLayout from './layouts/HomeLayout.tsx';
import Home from './pages/index.jsx';
import Chat from './pages/chat.jsx';
import * as React from 'react';
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr';

const theme = createTheme({
  colorSchemes: {
    dark: true,
  },
});

function App() {

  React.useEffect(() => {
    const newConnection = new HubConnectionBuilder()
      .withUrl('https://localhost:3111/chathub') // Match backend URL and hub route
      .configureLogging(LogLevel.Information)
      .withAutomaticReconnect()
      .build();   

    setConnection(newConnection);
  }, []);

  const [user, setUser] = React.useState(null);

const [messages, setMessages] = React.useState([]);

  const [salas, setSalas] = React.useState([]);
  const [sala, setSala] = React.useState(null);

  const [connection, setConnection] = React.useState(null);

  React.useEffect(() => {
        if (connection) {
            connection.start()
                .then(() => {
                    // Define client-side method the server can call
                    connection.on('NameSet', (data) => {
                        setUser(data);
                    });
                    connection.on('NameSetError', (data) => {
                        console.log('Error setting name on server: ', data);
                    });
                    connection.on('SalaSet', (data) => {
                        connection.invoke('ConectSala', data.id);
                    });
                    connection.on('SalasUpdate', (data) => {
                        setSalas(data);
                    });
                    connection.on('SalaUpdate', (data) => {
                        setSala(data);
                    });
                    connection.on('ReciverMessage', (message) => {
                      setMessages( messages => [...messages, message]);
                      
                    });
                    connection.on('SalaSetError', (data) => {
                        console.log('Error setting sala on server: ', data);
                    });
                    
                })
                .catch(err => console.error('Connection failed: ', err));
        }

        // Cleanup function to stop connection on component unmount
        return () => {
            if (connection) {
                connection.stop();
            }
        };
    }, [connection]);

  const RenderPage = () => {
    if(!sala){
      return <Home user={user} />
    }
    else{
      return <Chat user={user} chat={sala} messages={messages} connection={connection} />
    }
  }

  return (
  <ThemeProvider theme={theme}>
      <HomeLayout connection={connection} user={user} salas={salas} >
        <RenderPage />
      </HomeLayout>
  </ThemeProvider>
  )
}

export default App