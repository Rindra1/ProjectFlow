import { CompetenceDto } from "./competence.dto"
import { ContactDto } from "./contact.dto"
import { ExperienceDto } from "./experience.dto"
import { ProjetDto } from "./projet.dto"
import { UserLoginRequestDto } from "./user-login-request.dto"

export interface UtilisateurDto {
    resume : string
    nom : string
    prenom : string
    APropos : string
    UserImage : string
    titre : string
    StackMaitrise : string
    StackTechnique : string
    projets : ProjetDto[]
    Contacts : ContactDto[]
    Experiences : ExperienceDto[]
    Competences : CompetenceDto[]
    LoginRequest : UserLoginRequestDto
}
