import { Typography , Box, TextField, Button, Divider, FormControl, InputLabel, Select, MenuItem} from '@mui/material';
import * as React from 'react';

const fabStyle = {
  backgroundColor: '#525252',
  position: 'absolute',
  bottom: 0,
  right: 0,
  width: '100%',
  display: 'flex',
  boxSizing: 'border-box',
};

const msnUserStyle = {
  textAlign: 'right',
  paddingRight: 2,
};

const msnStyle = {
  marginTop: 2,
  display: 'flex',
  boxSizing: 'border-box',
};

const msnTextStyle = {
  display: 'inline-block',
  borderRadius: 2,
  bgcolor: 'primary.main',
  padding: 1,
  '&:hover': {
    bgcolor: 'primary.dark',
  },
  textAlign: 'left',
}

const msnTextStyleSend = {
  display: 'inline-block',
  borderRadius: 2,
  bgcolor: 'success.main',
  padding: 1,
  '&:hover': {
    bgcolor: 'success.dark',
  },
  textAlign: 'right',
}

function Chat({user, chat, messages, connection}) {

  const [userId, setUserId] = React.useState('0');
  const [message, setMessage] = React.useState('');

  const handleChange = (event) => {
    setUserId(event.target.value);
  };

  const handleMessageChange = (event) => {
    setMessage(event.target.value);
  };

  const handleSendMessage = () => {
    connection.invoke('SendMessage', message, userId);
    setMessage('');
  };

  return (
    <Box
      sx={{
        position: 'relative',
        minHeight: '100%',
      }}
    >
      {messages.map((message, index) => (
        <div style={message.user.id === user.id ? {textAlign:'right'} : {}} key={index}>
          <Box className={msnStyle} >          
            <Typography variant="subtitle1" sx={message.user.id === user.id ? msnUserStyle : {}}>
              {message.user.name}:
            </Typography>
          </Box>
          <Box sx={message.user.id === user.id ? msnTextStyleSend : msnTextStyle}>
            <Typography variant="body1" sx={message.user.id === user.id ? msnUserStyle : {}}>
                {message.message}
            </Typography>            
          </Box>
        </div>
      ))}
       
      <Box sx={fabStyle}>
        <FormControl sx={{ minWidth: 120 }}>
        <Select
          value={userId}
          onChange={handleChange}
          id="demo-simple-select"
        >
          <MenuItem value='0'>Todos</MenuItem>
          {chat.users.map((u) => (
            u.id !== user.id && <MenuItem key={u.id} value={u.id}>{u.name}</MenuItem>
          ))}
        </Select>
      </FormControl>
        <TextField fullWidth id="outlined-basic" variant="outlined" value={message} onChange={handleMessageChange} />
        <Button variant="contained" onClick={handleSendMessage}>Enviar</Button>
      </Box>
    </Box>
  );
}

export default Chat;