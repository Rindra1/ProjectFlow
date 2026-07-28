import { UtilisateurDto } from "./utilisateur.dto"

export interface ContactDto {
    IdContact : number
    TypeContact : string
    AdresseContact : string
    Utilisateur : UtilisateurDto
    IdUser : number
}
