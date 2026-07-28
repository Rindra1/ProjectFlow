import { UtilisateurDto } from "./utilisateur.dto"

export interface CompetenceDto {
    IdCompetence : number
    Nom : string
    Utilisateur : UtilisateurDto
}
