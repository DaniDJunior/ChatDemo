using ChatDemo.Server.Services;
using Microsoft.AspNetCore.SignalR;
using System.Xml.Linq;

namespace ChatDemo.Server.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ICacheService _cacheService;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(ICacheService cacheService, ILogger<ChatHub> logger)
        {
            _cacheService = cacheService;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            string id = Context.ConnectionId;

            // Exemplo: Armazenar informação do usuário conectado no cache
            await _cacheService.SetAsync<Models.UserChat>($"user:{id}", new Models.UserChat() { id = id, connected_at = DateTime.UtcNow }, TimeSpan.FromHours(1));

            _logger.LogInformation("Client connected: {ConnectionId}", id);

            List<Models.SalaChat>? salas = await _cacheService.GetAsync<List<Models.SalaChat>>("salas");

            if (salas == null)
            {
                salas = new List<Models.SalaChat>();
                await _cacheService.SetAsync($"salas", salas);
            }

            await base.OnConnectedAsync();

            await Clients.All.SendAsync("SalasUpdate", salas);

        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string id = Context.ConnectionId;

            List<Models.SalaChat>? salas = await _cacheService.GetAsync<List<Models.SalaChat>>("salas");

            if (salas == null)
            {
                salas = new List<Models.SalaChat>();
                await _cacheService.SetAsync($"salas", salas);
            }

            List<Models.UserChat>? users = await _cacheService.GetAsync<List<Models.UserChat>>("users");

            if (users == null)
            {
                users = new List<Models.UserChat>();
                await _cacheService.SetAsync($"users", users);
            }

            Models.UserChat? user = users.Where(x => x.id == id).FirstOrDefault();

            if (user != null)
            {
                if (user.salaId.HasValue)
                {
                    salas.Where(x => x.id == user.salaId.Value).FirstOrDefault()?.users.RemoveAll(x => x.id == id);
                }
            }

            if (users != null)
            {
                users.RemoveAll(x => x.id == id);
                await _cacheService.SetAsync($"users", users);
            }

            // Remover do cache quando desconectar
            await _cacheService.RemoveAsync($"user:{id}");

            _logger.LogInformation("Client disconnected: {ConnectionId}", id);

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SetName(string name)
        {
            string id = Context.ConnectionId;

            List<Models.UserChat>? users = await _cacheService.GetAsync<List<Models.UserChat>>("users");

            if (users == null)
            {
                users = new List<Models.UserChat>();
                await _cacheService.SetAsync($"users", users);
            }

            if (users.Exists(x => x.name == name))
            {
                await Clients.Caller.SendAsync("NameSetError", "User has already taken this name");
                return;
            }

            // Exemplo: Cache de dispositivos conectados
            Models.UserChat? user = await _cacheService.GetAsync<Models.UserChat>($"user:{id}");

            if (user != null)
            {
                user.name = name;

                await _cacheService.SetAsync($"user:{id}", user, TimeSpan.FromHours(1));

                users.Add(user);

                await _cacheService.SetAsync($"users", users);

                await Clients.Caller.SendAsync("NameSet", user);
            }
            else
            {
                await Clients.Caller.SendAsync("NameSetError", "User not found");
            }
        }

        public async Task AddSala(string salaName)
        {
            List<Models.SalaChat>? salas = await _cacheService.GetAsync<List<Models.SalaChat>>("salas");

            if (salas == null)
            {
                salas = new List<Models.SalaChat>();
                await _cacheService.SetAsync($"salas", salas);
            }

            if (salas.Exists(x => x.name == salaName))
            {
                await Clients.Caller.SendAsync("SalaSetError", "Room has already taken this name");
                return;
            }

            Models.SalaChat sala = new Models.SalaChat()
            {
                name = salaName,
                id = Guid.NewGuid(),
            };

            salas.Add(sala);
            await _cacheService.SetAsync($"salas", salas);

            await Clients.All.SendAsync("SalasUpdate", salas);

            await Clients.All.SendAsync("SalaSet", sala);
        }


        public async Task ConectSala(string salaId)
        {
            string userId = Context.ConnectionId;

            List<Models.UserChat>? users = await _cacheService.GetAsync<List<Models.UserChat>>("users");

            if (users == null)
            {
                await Clients.Caller.SendAsync("SysError", "Not users set");
                return;
            }

            Models.UserChat? user = users.Where(x => x.id == userId).FirstOrDefault();

            if (user == null)
            {
                await Clients.Caller.SendAsync("SysError", "User not set");
                return;
            }

            List<Models.SalaChat>? salas = await _cacheService.GetAsync<List<Models.SalaChat>>("salas");

            if (salas == null)
            {
                await Clients.Caller.SendAsync("SysError", "Not salas set");
                return;
            }

            Models.SalaChat? sala = salas.Where(x => x.id == new Guid(salaId)).FirstOrDefault();

            if (sala == null)
            {
                await Clients.Caller.SendAsync("SysError", "Sala not set");
                return;
            }

            if (user.salaId.HasValue)
            {
                salas.Where(x=>x.id == user.salaId.Value).FirstOrDefault()?.users.RemoveAll(x => x.id == userId);
            }

            user.salaId = sala.id;
            await _cacheService.SetAsync($"user:{userId}", user, TimeSpan.FromHours(1));

            if (!sala.users.Contains(user))
            {
                sala.users.Add(user);
                await _cacheService.SetAsync($"salas", salas);

                await Clients.All.SendAsync("SalasUpdate", salas);
                await Clients.All.SendAsync("SalaUpdate", sala);
            }

        }

        public async Task SendMessage(string message, string userIdSend)
        {
            string userId = Context.ConnectionId;

            List<Models.UserChat>? users = await _cacheService.GetAsync<List<Models.UserChat>>("users");

            if (users == null)
            {
                await Clients.Caller.SendAsync("SysError", "Not users set");
                return;
            }

            Models.UserChat? user = users.Where(x => x.id == userId).FirstOrDefault();

            if (user == null)
            {
                await Clients.Caller.SendAsync("SysError", "User not set");
                return;
            }

            if (!user.salaId.HasValue)
            {
                await Clients.Caller.SendAsync("SysError", "User not in a sala");
                return;
            }

            List<Models.SalaChat>? salas = await _cacheService.GetAsync<List<Models.SalaChat>>("salas");

            if (salas == null)
            {
                await Clients.Caller.SendAsync("SysError", "Not salas set");
                return;
            }

            Models.SalaChat? sala = salas.Where(x => x.id == user.salaId.Value).FirstOrDefault();

            if (sala == null)
            {
                await Clients.Caller.SendAsync("SysError", "Sala not set");
                return;
            }

            Models.MessageChat msg = new Models.MessageChat()
            {
                id = Guid.NewGuid(),
                user = user,
                message = message,
                date = DateTime.Now,
            };

            if(userIdSend == "0")
            {
                foreach (var u in sala.users)
                {
                    await Clients.Client(u.id).SendAsync("ReciverMessage", msg);
                }
            }
            else
            {
                await Clients.Caller.SendAsync("ReciverMessage", msg);
                await Clients.Client(userIdSend).SendAsync("ReciverMessage", msg);
            }
            

        }

        public async Task Check()
        {

        }
    }

}
