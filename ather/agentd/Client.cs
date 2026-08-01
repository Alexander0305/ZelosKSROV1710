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

namespace AgentD
{
    /// <summary>
    /// Represents a client connection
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
        /// Connection reference
        /// </summary>
        public IConnection? Connection { get; set; }

        public Client()
        {
            ConnID = 0;
            AccountID = 0;
            AreaID = 0;
        }
    }

    /// <summary>
    /// Multi-index container for clients with different lookup strategies
    /// </summary>
    public class ClientSet
    {
        private readonly Dictionary<uint, Client> _byId = new();
        private readonly Dictionary<uint, Client> _byAccount = new();
        private readonly Dictionary<uint, List<Client>> _byArea = new();

        /// <summary>
        /// Add a client to the set
        /// </summary>
        public void Add(Client client)
        {
            _byId[client.ConnID] = client;
            _byAccount[client.AccountID] = client;
            
            if (!_byArea.ContainsKey(client.AreaID))
                _byArea[client.AreaID] = new List<Client>();
            _byArea[client.AreaID].Add(client);
        }

        /// <summary>
        /// Remove a client by connection ID
        /// </summary>
        public bool RemoveById(uint connID)
        {
            if (_byId.TryGetValue(connID, out var client))
            {
                _byAccount.Remove(client.AccountID);
                if (_byArea.ContainsKey(client.AreaID))
                {
                    _byArea[client.AreaID].Remove(client);
                    if (_byArea[client.AreaID].Count == 0)
                        _byArea.Remove(client.AreaID);
                }
                return _byId.Remove(connID);
            }
            return false;
        }

        /// <summary>
        /// Get client by connection ID
        /// </summary>
        public Client? GetById(uint connID)
        {
            _byId.TryGetValue(connID, out var client);
            return client;
        }

        /// <summary>
        /// Get client by account ID
        /// </summary>
        public Client? GetByAccount(uint accountID)
        {
            _byAccount.TryGetValue(accountID, out var client);
            return client;
        }

        /// <summary>
        /// Get all clients by area ID
        /// </summary>
        public List<Client> GetByArea(uint areaID)
        {
            return _byArea.TryGetValue(areaID, out var clients) 
                ? new List<Client>(clients) 
                : new List<Client>();
        }
    }
}
