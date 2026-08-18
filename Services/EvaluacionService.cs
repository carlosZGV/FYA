using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class EvaluacionService : IEvaluacionService
    {
        private readonly IDocenteRepository _docenteRepository;
        private readonly IEvaluacionRepository _evaluacionRepository;

        public EvaluacionService(
            IDocenteRepository docenteRepository,
            IEvaluacionRepository evaluacionRepository)
        {
            _docenteRepository = docenteRepository;
            _evaluacionRepository = evaluacionRepository;
        }

        public async Task<EvaluacionesViewDto?> ObtenerEvaluaciones(
            int usuarioId,
            int asignacionId)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return null;
            }

            return await _evaluacionRepository.ObtenerEvaluaciones(
                docenteId.Value,
                asignacionId);
        }

        public async Task<(bool Exito, string Mensaje)> CrearEvaluacion(
            int usuarioId,
            CrearEvaluacionDto dto)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return (false, "No se encontró el docente.");
            }

            var pertenece = await _evaluacionRepository.DocenteTieneAsignacion(
                docenteId.Value,
                dto.AsignacionID);

            if (!pertenece)
            {
                return (false, "No tiene acceso a esta asignación.");
            }

            var pesoActual = await _evaluacionRepository.ObtenerPesoAcumulado(
                dto.AsignacionID,
                dto.Bimestre);

            if (pesoActual + dto.Peso > 100)
            {
                return (
                    false,
                    $"El peso acumulado del bimestre sería {pesoActual + dto.Peso}%. No puede superar 100%."
                );
            }

            var evaluacion = new Evaluacion
            {
                AsignacionID = dto.AsignacionID,
                Nombre = dto.Nombre.Trim(),
                Tipo = dto.Tipo,
                Bimestre = dto.Bimestre,
                Peso = dto.Peso,
                Fecha = dto.Fecha
            };

            await _evaluacionRepository.CrearEvaluacion(evaluacion);

            return (true, "Evaluación registrada correctamente.");
        }
    }
}
