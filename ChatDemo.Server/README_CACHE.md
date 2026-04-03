# Implementação de Cache - ChatDemo.Server

## 📋 Visão Geral

Esta aplicação suporta **duas estratégias de cache**:

### 1. **MemoryCache** (Padrão - Já Configurado)
- ✅ Cache em memória local
- ✅ Rápido e simples
- ✅ Ideal para single-instance
- ⚠️ Dados perdidos ao reiniciar
- ⚠️ Não compartilhado entre múltiplas instâncias

### 2. **Redis** (Para Produção/Escalabilidade)
- ✅ Cache distribuído
- ✅ Compartilhado entre múltiplas instâncias
- ✅ Persistente
- ✅ Suporta SignalR backplane
- ⚠️ Requer servidor Redis

---

## 🚀 Como Usar (Já Implementado)

O cache já está configurado e pode ser usado em qualquer lugar da aplicação através da injeção de dependência:

```csharp
public class MeuServico
{
    private readonly ICacheService _cache;

    public MeuServico(ICacheService cache)
    {
        _cache = cache;
    }

    public async Task ExemploUso()
    {
        // Salvar no cache
        await _cache.SetAsync("minhaChave", "meuValor", TimeSpan.FromMinutes(10));

        // Buscar do cache
        var valor = await _cache.GetAsync<string>("minhaChave");

        // Remover do cache
        await _cache.RemoveAsync("minhaChave");
    }
}
```

### Exemplos no ChatHub:

1. **Cache de conexões ativas** - `connection:{connectionId}`
2. **Cache de dispositivos** - `device:{id}`
3. **Cache de tópicos MQTT** - `mqtt:topic:{topic}`

---

## 🔧 Migrar para Redis

### Passo 1: Instalar pacote NuGet

```bash
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
```

### Passo 2: Atualizar `Program.cs`

Comentar/remover:
```csharp
// builder.Services.AddMemoryCache();
// builder.Services.AddSingleton<ICacheService, MemoryCacheService>();
```

Adicionar:
```csharp
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "ChatDemo:";
});

builder.Services.AddSingleton<ICacheService, RedisCacheService>();
```

### Passo 3: Configurar `appsettings.json`

```json
{
  "ConnectionStrings": {
    "Redis": "localhost:6379"
  }
}
```

### Passo 4: Docker Compose (Opcional)

Adicionar Redis ao seu `docker-compose.yml`:

```yaml
services:
  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    volumes:
      - redis-data:/data

volumes:
  redis-data:
```

### Passo 5: SignalR Backplane (Opcional - Para múltiplas instâncias)

Se você escalar para múltiplas instâncias do servidor, adicione também:

```bash
dotnet add package Microsoft.AspNetCore.SignalR.StackExchangeRedis
```

No `Program.cs`:
```csharp
builder.Services.AddSignalR()
    .AddStackExchangeRedis(builder.Configuration.GetConnectionString("Redis"), options =>
    {
        options.Configuration.ChannelPrefix = "ChatDemo";
    });
```

---

## 📊 Comparação

| Característica | MemoryCache | Redis |
|---------------|-------------|-------|
| Performance | ⚡ Muito rápida | ⚡ Rápida (rede) |
| Escalabilidade | ❌ Single instance | ✅ Multi-instance |
| Persistência | ❌ Volátil | ✅ Persistente |
| Complexidade | ✅ Simples | ⚠️ Moderada |
| Custo | ✅ Grátis | 💰 Requer servidor |
| Uso de Memória | 📈 Servidor local | 📊 Servidor Redis |

---

## 🎯 Recomendação

- **Desenvolvimento/Testes**: Use `MemoryCache` (já configurado)
- **Produção Single-Instance**: Use `MemoryCache`
- **Produção Multi-Instance/Load Balanced**: Use `Redis`
- **Alta Disponibilidade**: Use `Redis` com SignalR Backplane

---

## 🧪 Testar

Execute a aplicação e observe os logs para ver o cache em ação:

```
info: ChatDemo.Server.Hubs.ChatHub[0]
      Client connected: abc123
dbug: ChatDemo.Server.Services.MemoryCacheService[0]
      Cache set for key: connection:abc123, expiration: 01:00:00
```

---

## 📝 Padrões de Uso

### Cache de Sessão de Usuário
```csharp
await _cache.SetAsync($"user:{userId}", userData, TimeSpan.FromHours(24));
```

### Cache de Configuração
```csharp
var config = await _cache.GetAsync<Configuration>("app:config");
if (config == null)
{
    config = await _repository.GetConfigurationAsync();
    await _cache.SetAsync("app:config", config, TimeSpan.FromMinutes(5));
}
```

### Cache Aside Pattern
```csharp
public async Task<Device> GetDeviceAsync(string id)
{
    var key = $"device:{id}";
    var cached = await _cache.GetAsync<Device>(key);
    
    if (cached != null)
        return cached;
    
    var device = await _database.GetDeviceAsync(id);
    await _cache.SetAsync(key, device, TimeSpan.FromMinutes(30));
    
    return device;
}
```

---

## 🔍 Monitoramento

Para Redis, você pode usar ferramentas como:
- **RedisInsight** - GUI oficial do Redis
- **redis-cli** - CLI para debug
- Comando `MONITOR` para ver operações em tempo real

```bash
redis-cli MONITOR
```

---

## 🆘 Troubleshooting

### Cache não persiste entre requisições
- Verifique se o serviço está registrado como `Singleton`
- Para Redis: verifique a conexão no `appsettings.json`

### Alta latência
- MemoryCache: verifique uso de memória do servidor
- Redis: verifique latência de rede e configuração do Redis

### Dados desatualizados
- Ajuste o tempo de expiração
- Implemente invalidação de cache quando dados mudarem
