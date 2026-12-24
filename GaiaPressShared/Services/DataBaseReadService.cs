// GaiaPressShared/Services/DatabaseReadService.cs
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using GaiaPressShared.Models;

namespace GaiaPressShared.Services
{
    public class DatabaseReadService
    {
        private readonly string _connectionString;

        public DatabaseReadService()
        {
            _connectionString = "Server=localhost;Database=GaiaPress;User Id=sa;Password=;";
        }

        /// <summary>
        /// Récupère toutes les lignes d'une table
        /// </summary>
        public DataTable GetAllFromTable(string tableName)
        {
            var table = new DataTable();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"SELECT * FROM [{tableName}]";
                    var adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(table);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lecture {tableName} : {ex.Message}");
            }
            return table;
        }

        /// <summary>
        /// Récupère les lignes filtrées d'une table
        /// </summary>
        public DataTable GetFromTable(string tableName, string whereClause)
        {
            var table = new DataTable();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"SELECT * FROM [{tableName}] WHERE {whereClause}";
                    var adapter = new SqlDataAdapter(query, connection);
                    adapter.Fill(table);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lecture {tableName} : {ex.Message}");
            }
            return table;
        }

        /// <summary>
        /// Récupère une ligne spécifique par ID (String)
        /// </summary>
        public DataRow GetByRefId(string tableName, string idColumnName, string id)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"SELECT * FROM [{tableName}] WHERE [{idColumnName}] = @ID";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ID", id);

                    var adapter = new SqlDataAdapter(command);
                    var table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count > 0)
                        return table.Rows[0];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lecture {tableName} (ID={id}) : {ex.Message}");
            }
            return null;
        }

        /// <summary>
        /// Récupère une ligne spécifique par ID (Integer)
        /// </summary>
        public DataRow GetById(string tableName, string idColumnName, int id)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"SELECT * FROM [{tableName}] WHERE [{idColumnName}] = @ID";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ID", id);

                    var adapter = new SqlDataAdapter(command);
                    var table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count > 0)
                        return table.Rows[0];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lecture {tableName} (ID={id}) : {ex.Message}");
            }
            return null;
        }

        /// <summary>
        /// Récupère les enfants d'un parent (par clé étrangère - String)
        /// </summary>
        public DataTable GetChildrenByParentRef(string childTable, string foreignKeyColumn, string parentId)
        {
            var table = new DataTable();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"SELECT * FROM [{childTable}] WHERE [{foreignKeyColumn}] = @ParentID ORDER BY Ind";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ParentID", parentId);

                    var adapter = new SqlDataAdapter(command);
                    adapter.Fill(table);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lecture enfants : {ex.Message}");
            }
            return table;
        }

        /// <summary>
        /// Récupère les enfants d'un parent (par clé étrangère - Integer)
        /// </summary>
        public DataTable GetChildrenByParentId(string childTable, string foreignKeyColumn, int parentId)
        {
            var table = new DataTable();
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"SELECT * FROM [{childTable}] WHERE [{foreignKeyColumn}] = @ParentID ORDER BY Ind";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ParentID", parentId);

                    var adapter = new SqlDataAdapter(command);
                    adapter.Fill(table);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lecture enfants : {ex.Message}");
            }
            return table;
        }

        // ============================================
        // MÉTHODES SPÉCIFIQUES AUX Chantier & FORAGES
        // ============================================

        public DataTable GetAllChantier() => GetAllFromTable("Chantier");
        public DataRow GetChantierById(string refChantier) => GetByRefId("Chantier", "RefChantier", refChantier);
        public DataTable GetAllForages() => GetAllFromTable("Forage");
        public DataTable GetForagesByChantier(string chantierId) => GetChildrenByParentRef("Forage", "RefChantier", chantierId);

        // ============================================
        // MÉTHODES SPÉCIFIQUES AUX ESSAIS DE FORAGE
        // ============================================

        public DataTable GetAllEssaiForages() => GetAllFromTable("EssaiForage");
        public DataTable GetEssaisByForage(string forageId) => GetChildrenByParentRef("EssaiForage", "RefForage", forageId);
        public DataRow GetEssaiForageByRef(string refEssai) => GetByRefId("EssaiForage", "RefEssai", refEssai);
        public DataTable GetMesuresByEssaiForage(string refEssai) => GetChildrenByParentRef("MesureEssaiForage", "RefEssai", refEssai);

        // ============================================
        // MÉTHODES SPÉCIFIQUES AUX SONDES
        // ============================================

        public DataTable GetAllSondes() => GetAllFromTable("Sonde");
        public DataRow GetSondeByRef(string refSonde) => GetByRefId("Sonde", "RefSonde", refSonde);

        // ============================================
        // ESSAIS D'EXPANSION - MÉTHODES SPÉCIFIQUES
        // ============================================

        public DataTable GetAllEssaisExpansion() => GetAllFromTable("EssaiExpansion");
        public DataTable GetEssaisExpansionBySonde(string refSonde) => GetChildrenByParentRef("EssaiExpansion", "RefSonde", refSonde);
        public DataRow GetEssaiExpansionByRef(string refEssai) => GetByRefId("EssaiExpansion", "RefEssai", refEssai);
        public DataTable GetMesureExpansionByEssai(string refEssai) => GetChildrenByParentRef("MesureExpansion", "RefEssai", refEssai);

        // ============================================
        // ESSAIS DE RÉSISTANCE - MÉTHODES SPÉCIFIQUES
        // ============================================

        public DataTable GetAllEssaisResistanceDb() => GetAllFromTable("EssaiResistance");
        public DataTable GetEssaisResistanceDbBySonde(string refSonde) => GetChildrenByParentRef("EssaiResistance", "RefSonde", refSonde);
        public DataRow GetEssaiResistanceByRef(string refEssai) => GetByRefId("EssaiResistance", "RefEssai", refEssai);
        public DataTable GetMesuresResistanceDbByEssai(string refEssai) => GetChildrenByParentRef("MesureResistance", "RefEssai", refEssai);

        // ============================================
        // ESSAIS DE PERTE DE CHARGE - MÉTHODES SPÉCIFIQUES
        // ============================================

        public DataTable GetAllEssaisPerteDeCharge() => GetAllFromTable("EssaiPerteDeCharge");
        public DataTable GetEssaisPerteDeChargeBySonde(string refSonde) => GetChildrenByParentRef("EssaiPerteDeCharge", "RefSonde", refSonde);
        public DataRow GetEssaiPerteDeChargeByRef(string refEssai) => GetByRefId("EssaiPerteDeCharge", "RefEssai", refEssai);
        public DataTable GetMesuresPerteDeChargeByEssai(string refEssai) => GetChildrenByParentRef("MesurePerteDeCharge", "RefEssai", refEssai);

        // ============================================
        // MÉTHODES SPÉCIFIQUES AUX SOLS
        // ============================================

        public DataTable GetAllSols() => GetAllFromTable("Sol");
        public DataRow GetSolById(int solId) => GetById("Sol", "SolId", solId);
        public DataRow GetSolByRef(string refSol) => GetByRefId("Sol", "RefSol", refSol);
    }
}
