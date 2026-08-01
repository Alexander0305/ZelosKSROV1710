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
    /// Represents an area server connection
    /// </summary>
    public class Area
    {
        /// <summary>
        /// Assigned reference ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Current connection state
        /// </summary>
        public bool State { get; set; }

        /// <summary>
        /// Active status
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Server host
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Server listening port
        /// </summary>
        public string Port { get; set; }

        /// <summary>
        /// Attached zones
        /// </summary>
        public HashSet<int> Zones { get; set; }

        /// <summary>
        /// Reconnection timer
        /// </summary>
        public Timer? Timer { get; set; }

        /// <summary>
        /// Area server connection
        /// </summary>
        public IConnection? Connection { get; set; }

        public Area()
        {
            ID = 0;
            State = false;
            Active = false;
            Host = string.Empty;
            Port = string.Empty;
            Zones = new HashSet<int>();
        }
    }

    /// <summary>
    /// Interface for connection handling
    /// </summary>
    public interface IConnection
    {
        // Connection interface methods to be implemented
    }
}
