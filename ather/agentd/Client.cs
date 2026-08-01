/*********************************************************************************
 *
 * This file is part of ZelosOnline.
 *
 * ZelosOnline is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Affero General Public License as
 * published by the Free Software Foundation, either version 3 of the
 * License, or (at your option) any later version.
 *
 * ZelosOnline is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Affero General Public License for more details.
 *
 * You should have received a copy of the GNU Affero General Public License
 * along with this program.  If not, see <http://www.gnu.org/licenses/>.
 *
 * Copyright  2013  Rafael Dominguez (npcdoom)
 *
 *********************************************************************************/

using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace Ather.AgentD
{
    /// <summary>
    /// Represents a client connection with indexing capabilities.
    /// </summary>
    public class Client
    {
        /// <summary>
        /// Connection ID
        /// </summary>
        public uint ConnID { get; set; }

        /// <summary>
        /// Account ID
        /// </summary>
        public uint AccountID { get; set; }

        /// <summary>
        /// Area ID
        /// </summary>
        public uint AreaID { get; set; }

        /// <summary>
        /// Connection object
        /// </summary>
        public TcpClient? Connection { get; set; }

        public Client()
        {
            ConnID = 0;
            AccountID = 0;
            AreaID = 0;
        }
    }

    /// <summary>
    /// Client collection with multiple indexing strategies.
    /// </summary>
    public class ClientSet
    {
        private readonly Dictionary<uint, Client> _byConnID = new();
        private readonly Dictionary<uint, Client> _byAccountID = new();
        private readonly Dictionary<uint, List<Client>> _byAreaID = new();

        /// <summary>
        /// Add a client to the collection.
        /// </summary>
        public void Add(Client client)
        {
            _byConnID[client.ConnID] = client;
            _byAccountID[client.AccountID] = client;

            if (!_byAreaID.ContainsKey(client.AreaID))
            {
                _byAreaID[client.AreaID] = new List<Client>();
            }
            _byAreaID[client.AreaID].Add(client);
        }

        /// <summary>
        /// Remove a client by connection ID.
        /// </summary>
        public bool RemoveByConnID(uint connID)
        {
            if (_byConnID.TryGetValue(connID, out var client))
            {
                _byAccountID.Remove(client.AccountID);
                if (_byAreaID.TryGetValue(client.AreaID, out var areaList))
                {
                    areaList.Remove(client);
                    if (areaList.Count == 0)
                    {
                        _byAreaID.Remove(client.AreaID);
                    }
                }
                return _byConnID.Remove(connID);
            }
            return false;
        }

        /// <summary>
        /// Get client by connection ID.
        /// </summary>
        public Client? GetByConnID(uint connID)
        {
            return _byConnID.TryGetValue(connID, out var client) ? client : null;
        }

        /// <summary>
        /// Get client by account ID.
        /// </summary>
        public Client? GetByAccountID(uint accountID)
        {
            return _byAccountID.TryGetValue(accountID, out var client) ? client : null;
        }

        /// <summary>
        /// Get all clients by area ID.
        /// </summary>
        public List<Client> GetByAreaID(uint areaID)
        {
            return _byAreaID.TryGetValue(areaID, out var list) ? list : new List<Client>();
        }
    }
}
