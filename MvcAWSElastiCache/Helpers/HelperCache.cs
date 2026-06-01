using StackExchange.Redis;

namespace MvcAWSElastiCache.Helpers
{
    public class HelperCache
    {
        private static Lazy<ConnectionMultiplexer>
            CreateConneciton = new Lazy<ConnectionMultiplexer>(() =>
            {
                //NUESTRA CADENA DE CONEXION
                string connectionString = @"cache-coches.uw7f3p.ng.0001.use1.cache.amazonaws.com:6379";
                return ConnectionMultiplexer.Connect(connectionString);
            });

        public static ConnectionMultiplexer Connection
        {
            get
            {
                return CreateConneciton.Value;
            }
        }
    }
}
