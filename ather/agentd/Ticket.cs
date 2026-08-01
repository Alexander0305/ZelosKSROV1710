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
using System.Net.Sockets;

namespace Ather.AgentD
{
    /// <summary>
    /// Represents a login ticket for authentication.
    /// </summary>
    public class Ticket
    {
        /// <summary>
        /// Ticket ID
        /// </summary>
        public uint ID { get; set; }

        /// <summary>
        /// Username
        /// </summary>
        public string Usr { get; set; }

        /// <summary>
        /// Password
        /// </summary>
        public string Pw { get; set; }

        /// <summary>
        /// Host
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Connection object
        /// </summary>
        public TcpClient? Conn { get; set; }

        public Ticket()
        {
            ID = 0;
            Usr = string.Empty;
            Pw = string.Empty;
            Host = string.Empty;
        }
    }
}
