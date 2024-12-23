using FitnessBL.Model;
using FitnessDL.Model;

public static class EquipmentMapper
{
    public static Equipment MapToDomain(EquipmentEF ef)
    {
        if (ef == null)
            throw new ArgumentNullException(nameof(ef), "Het EquipmentEF object mag niet null zijn.");

        return new Equipment(
            ef.EquipmentId,
            ef.DeviceType,
            ef.InMaintenance  
        );
    }

    public static EquipmentEF MapToEF(Equipment domain)
    {
        if (domain == null)
            throw new ArgumentNullException(nameof(domain), "Het Equipment object mag niet null zijn.");

        return new EquipmentEF
        {
            EquipmentId = domain.EquipmentId,
            DeviceType = domain.DeviceType,
            InMaintenance = domain.InMaintenance  
        };
    }
}