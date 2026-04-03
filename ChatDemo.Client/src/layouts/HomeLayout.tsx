import { Box, Container, List, ListItem, ListItemIcon, ListItemButton, ListItemText, Divider, TextField, chipClasses } from "@mui/material";
import { Outlet } from "react-router-dom";
import QuestionAnswerIcon from '@mui/icons-material/QuestionAnswer';
import AddBoxIcon from '@mui/icons-material/AddBox';
import { Link, useNavigate } from "react-router-dom";
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogTitle from '@mui/material/DialogTitle';
import Button from '@mui/material/Button';
import * as React from 'react';
import type { HubConnection } from '@microsoft/signalr';

let menuSize = 300;

function HomeLayout({connection, user, salas, children}: {connection : HubConnection, user: any, salas: any[], children: React.ReactNode}) {
  const [open, setOpen] = React.useState(false);

  const [name, setName] = React.useState('');
  const [sala, setSala] = React.useState('');

  const handleClickOpen = () => {
    setOpen(true);
  };

  function handleNameChange(e: any) {
    const newValue = e.target.value;
    setName(newValue);
  }

  function handleSalaChange(e: any) {
    const newValue = e.target.value;
    setSala(newValue);
  }

  const handleClose = () => {
    setOpen(false);
  };

  const AddUser = () => {
    connection.invoke('SetName', name);
  }

  const AddSala = () => {
    connection.invoke('AddSala', sala);
  }

  const InSala = (sala : any) => {
    connection.invoke('ConectSala', sala.id);
  }

  return (
    <Container maxWidth={false} disableGutters style={{ backgroundColor: '#CCC', minHeight: '100vh' }} >
      <Box sx={{ display: 'flex', justifyContent: 'center' }}>
        <Box sx={{ width: '100%', minHeight: '100vh', maxWidth: menuSize, bgcolor: 'background.paper' }}>
            {!user &&
                <>
                <nav aria-label="main mailbox folders">
                <List sx={{mr: 2, mt:2}}>
                <ListItem  disablePadding>
                <TextField fullWidth id="outlined-basic" label="Nome" variant="outlined" value={name} onChange={handleNameChange} />
            </ListItem>
            <ListItem sx={{display:'flex', justifyContent: 'right'}}  disablePadding>
            <Button sx={{mt: 2}} variant="contained" onClick={AddUser}>Contained</Button>
            </ListItem>
            </List>
            </nav>
                </>
            }
            {user &&
            <>
            <nav aria-label="main mailbox folders">
                <List>
                    {salas.map((sala) => (
                        <ListItem key={sala.id} disablePadding>
                            <ListItemButton onClick={() => InSala(sala)}>
                                <ListItemIcon>
                                    <QuestionAnswerIcon />
                                </ListItemIcon>
                                <ListItemText primary={sala.name} sx={{color: 'text.primary'}} />
                            </ListItemButton>
                        </ListItem>
                    ))}
                </List>
            </nav>
            <Divider />
            <nav aria-label="secondary mailbox folders">
                <List>
                <ListItem disablePadding>
                    <ListItemButton onClick={handleClickOpen}>
                    <ListItemIcon>
                        <AddBoxIcon />
                    </ListItemIcon>
                    <ListItemText primary={'Nova Sala'} sx={{color: 'text.primary'}} />
                    </ListItemButton>
                </ListItem>
                </List>
            </nav>
            </>
}
            </Box>
        <Box sx={{ flexGrow: 1, maxWidth: `calc(100% - ${menuSize}px)`, p: 2 }}>
          {/* <Outlet /> */}
          {children}
        </Box>
      </Box>
      <Dialog
        open={open}
        onClose={handleClose}
        aria-labelledby="alert-dialog-title"
        aria-describedby="alert-dialog-description"
      >
        <DialogTitle id="alert-dialog-title">
          {"Nova Sala"}
        </DialogTitle>
        <DialogContent>
          <TextField fullWidth id="outlined-basic" label="Sala" variant="outlined" value={sala} onChange={handleSalaChange} />
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Cancelar</Button>
          <Button onClick={() => { handleClose(); AddSala(); }} autoFocus>
            Confirmar
          </Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
}

export default HomeLayout;